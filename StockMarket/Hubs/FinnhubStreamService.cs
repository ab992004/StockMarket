using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;

namespace StockMarket.Hubs
{
  /// <summary>
  /// Keeps ONE WebSocket connection open to Finnhub (server side, so the token stays private)
  /// and pushes every trade to the matching SignalR group (one group per stock symbol).
  /// </summary>
  public class FinnhubStreamService : BackgroundService
  {
    private readonly IHubContext<StockHub> _hubContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<FinnhubStreamService> _logger;

    private readonly ConcurrentDictionary<string, int> _subscribers = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private ClientWebSocket? _socket;

    public FinnhubStreamService(
      IHubContext<StockHub> hubContext,
      IConfiguration configuration,
      ILogger<FinnhubStreamService> logger)
    {
      _hubContext = hubContext;
      _configuration = configuration;
      _logger = logger;
    }

    #region Subscriptions (called by the hub)

    public async Task SubscribeAsync(string symbol)
    {
      int count = _subscribers.AddOrUpdate(symbol, 1, (_, current) => current + 1);

      if (count == 1)
        await SendAsync("subscribe", symbol);
    }

    public async Task UnsubscribeAsync(string symbol)
    {
      while (_subscribers.TryGetValue(symbol, out int current))
      {
        if (current <= 1)
        {
          if (_subscribers.TryRemove(new KeyValuePair<string, int>(symbol, current)))
          {
            await SendAsync("unsubscribe", symbol);
            return;
          }
        }
        else if (_subscribers.TryUpdate(symbol, current - 1, current))
        {
          return;
        }
      }
    }

    #endregion

    #region Connection loop

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
      string? token = _configuration["FinnhubToken"];
      if (string.IsNullOrWhiteSpace(token))
      {
        _logger.LogWarning("FinnhubToken is not configured. Live price streaming is disabled.");
        return;
      }

      TimeSpan delay = TimeSpan.FromSeconds(2);

      while (!stoppingToken.IsCancellationRequested)
      {
        try
        {
          using var socket = new ClientWebSocket();
          await socket.ConnectAsync(new Uri($"wss://ws.finnhub.io?token={token}"), stoppingToken);
          _socket = socket;
          _logger.LogInformation("Connected to Finnhub WebSocket.");
          delay = TimeSpan.FromSeconds(2);

          // After a (re)connect, subscribe again to everything clients are watching
          foreach (string symbol in _subscribers.Keys)
            await SendAsync("subscribe", symbol);

          await ReceiveLoopAsync(socket, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
          break;
        }
        catch (Exception ex)
        {
          _logger.LogWarning(ex, "Finnhub WebSocket error. Reconnecting in {Delay}s.", delay.TotalSeconds);
        }
        finally
        {
          _socket = null;
        }

        try
        {
          await Task.Delay(delay, stoppingToken);
        }
        catch (OperationCanceledException)
        {
          break;
        }

        delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 60)); // exponential backoff, max 60s
      }
    }

    private async Task ReceiveLoopAsync(ClientWebSocket socket, CancellationToken ct)
    {
      var buffer = new byte[8192];
      using var message = new MemoryStream();

      while (socket.State == WebSocketState.Open && !ct.IsCancellationRequested)
      {
        message.SetLength(0);
        WebSocketReceiveResult result;

        do
        {
          result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), ct);

          if (result.MessageType == WebSocketMessageType.Close)
          {
            _logger.LogInformation("Finnhub closed the WebSocket.");
            return;
          }

          message.Write(buffer, 0, result.Count);
        }
        while (!result.EndOfMessage);

        await HandleMessageAsync(message.ToArray(), ct);
      }
    }

    #endregion

    #region Messages

    /* Sample message from Finnhub:
       {"data":[{"p":220.89,"s":"MSFT","t":1575526691134,"v":100}],"type":"trade"} */
    private async Task HandleMessageAsync(byte[] payload, CancellationToken ct)
    {
      try
      {
        using JsonDocument doc = JsonDocument.Parse(payload);
        JsonElement root = doc.RootElement;

        string? type = root.TryGetProperty("type", out JsonElement typeEl) ? typeEl.GetString() : null;

        if (type == "error")
        {
          string? msg = root.TryGetProperty("msg", out JsonElement msgEl) ? msgEl.GetString() : "unknown";
          _logger.LogWarning("Finnhub error message: {Message}", msg);
          return;
        }

        if (type != "trade" || !root.TryGetProperty("data", out JsonElement data) || data.ValueKind != JsonValueKind.Array)
          return; // "ping" or anything else

        // A message can hold many trades; only the latest per symbol matters for the UI
        var latest = new Dictionary<string, TradeUpdate>(StringComparer.OrdinalIgnoreCase);

        foreach (JsonElement trade in data.EnumerateArray())
        {
          string? symbol = trade.GetProperty("s").GetString();
          if (symbol is null) continue;

          latest[symbol] = new TradeUpdate(
            symbol.ToUpperInvariant(),
            trade.GetProperty("p").GetDouble(),
            trade.GetProperty("t").GetInt64(),
            trade.TryGetProperty("v", out JsonElement v) ? v.GetDouble() : 0);
        }

        foreach (TradeUpdate update in latest.Values)
        {
          await _hubContext.Clients.Group(update.Symbol).SendAsync("ReceiveTrade", update, ct);
        }
      }
      catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
      {
        _logger.LogWarning(ex, "Could not parse a Finnhub message.");
      }
    }

    private async Task SendAsync(string type, string symbol)
    {
      ClientWebSocket? socket = _socket;
      if (socket is null || socket.State != WebSocketState.Open)
        return; // will be (re)subscribed when the connection opens

      byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { type, symbol }));

      await _sendLock.WaitAsync();
      try
      {
        await socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
      }
      catch (Exception ex)
      {
        _logger.LogWarning(ex, "Could not send {Type} for {Symbol} to Finnhub.", type, symbol);
      }
      finally
      {
        _sendLock.Release();
      }
    }

    #endregion
  }

  /// <summary>Payload sent to the browser. SignalR serializes it as camelCase: symbol, price, timestamp, volume.</summary>
  public record TradeUpdate(string Symbol, double Price, long Timestamp, double Volume);
}