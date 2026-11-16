using Microsoft.Extensions.Logging;
using RepositroyContracts;
using SerilogTimings;
using ServiceContracts.FinnhubServiceContracts;
namespace Services
{
  public class FinnhubSearchStocksService : IFinnhubSearchStocksService
  {
    private readonly IFinnhubRepository _finnhubRepository;
    private readonly ILogger<FinnhubSearchStocksService> _logger;
    public FinnhubSearchStocksService(IFinnhubRepository finnhubRepository, ILogger<FinnhubSearchStocksService> logger)
    {
      _finnhubRepository = finnhubRepository;
      _logger = logger;
    }
    public async Task<Dictionary<string, object>?> SearchStocks(string stockSymbolToSearch)
    {
      _logger.LogInformation("SearchStocks method of FinnhubService invoked at {DT}", DateTime.UtcNow.ToLongTimeString());
      Dictionary<string, object>? dict;
      using (Operation.Time("SearchStocks"))
      {
        dict = await _finnhubRepository.SearchStocks(stockSymbolToSearch);
      }
      return dict;
    }
  }
}
