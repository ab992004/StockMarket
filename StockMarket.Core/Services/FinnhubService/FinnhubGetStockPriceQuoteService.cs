using Microsoft.Extensions.Logging;
using RepositroyContracts;
using SerilogTimings;
using ServiceContracts.FinnhubServiceContracts;
namespace Services
{
  public class FinnhubGetStockPriceQuoteService : IFinnhubGetStockPriceQuoteService
  {
    private readonly IFinnhubRepository _finnhubRepository;
    private readonly ILogger<FinnhubGetStockPriceQuoteService> _logger;
    public FinnhubGetStockPriceQuoteService(IFinnhubRepository finnhubRepository, ILogger<FinnhubGetStockPriceQuoteService> logger)
    {
      _finnhubRepository = finnhubRepository;
      _logger = logger;
    }
    public async Task<Dictionary<string, object>?> GetStockPriceQuote(string stockSympol)
    {
      _logger.LogInformation("GetStockPriceQuote method of FinnhubService invoked at {DT}", DateTime.UtcNow.ToLongTimeString());
      Dictionary<string, object>? dict;
      using (Operation.Time("GetStockPriceQuote"))
      {
        dict = await _finnhubRepository.GetStockPriceQuote(stockSympol);
      }
      return dict;
    }
  }
}
