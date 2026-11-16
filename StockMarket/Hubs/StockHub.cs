using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;

namespace StockMarket.Hubs
{
  public class StockHub : Hub
  {
    private const string SymbolsKey = "symbols";
    private static readonly Regex SymbolPattern = new(@"^[A-Za-z0-9.\-:]{1,20}$", RegexOptions.Compiled);

    private readonly FinnhubStreamService _stream;

    public StockHub(FinnhubStreamService stream)
    {
      _stream = stream;
    }

    /// <summary>
    /// Called from the browser: connection.invoke("Subscribe", "MSFT")
    /// </summary>
    public async Task Subscribe(string symbol)
    {
      if (string.IsNullOrWhiteSpace(symbol) || !SymbolPattern.IsMatch(symbol))
        throw new HubException("Invalid stock symbol.");

      symbol = symbol.ToUpperInvariant();

      var symbols = GetSymbols();
      if (!symbols.Add(symbol))
        return;

      await Groups.AddToGroupAsync(Context.ConnectionId, symbol);
      await _stream.SubscribeAsync(symbol);
    }

    public async Task Unsubscribe(string symbol)
    {
      if (string.IsNullOrWhiteSpace(symbol))
        return;

      symbol = symbol.ToUpperInvariant();

      if (!GetSymbols().Remove(symbol))
        return;

      await Groups.RemoveFromGroupAsync(Context.ConnectionId, symbol);
      await _stream.UnsubscribeAsync(symbol);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
      foreach (string symbol in GetSymbols().ToList())
      {
        await _stream.UnsubscribeAsync(symbol);
      }

      await base.OnDisconnectedAsync(exception);
    }

    private HashSet<string> GetSymbols()
    {
      if (Context.Items[SymbolsKey] is not HashSet<string> symbols)
      {
        symbols = new HashSet<string>();
        Context.Items[SymbolsKey] = symbols;
      }
      return symbols;
    }
  }
}