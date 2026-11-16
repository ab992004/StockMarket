using Microsoft.Extensions.Logging;
using RepositroyContracts;
using SerilogTimings;
using ServiceContracts.FinnhubServiceContracts;
namespace Services
{
  public class FinnhubGetStocksService : IFinnhubGetStocksService
  {
    private readonly IFinnhubRepository _finnhubRepository;
    private readonly ILogger<FinnhubGetStocksService> _logger;
    public FinnhubGetStocksService(IFinnhubRepository finnhubRepository, ILogger<FinnhubGetStocksService> logger)
    {
      _finnhubRepository = finnhubRepository;
      _logger = logger;
    }
    public async Task<List<Dictionary<string, string>>?> GetStocks()
    {
      _logger.LogInformation("GetStocks method of FinnhubService invoked at {DT}", DateTime.UtcNow.ToLongTimeString());
      List<Dictionary<string, string>>? dict;
      using (Operation.Time("GetStocks"))
      {
        dict = await _finnhubRepository.GetStocks();
      }
      return dict;
    }
  }
}
