using Microsoft.Extensions.Logging;
using RepositroyContracts;
using SerilogTimings;
using ServiceContracts.FinnhubServiceContracts;
namespace Services
{
  public class FinnhubGetCompanyProfileService : IFinnhubGetCompanyProfileService
  {
    private readonly IFinnhubRepository _finnhubRepository;
    private readonly ILogger<FinnhubGetCompanyProfileService> _logger;
    public FinnhubGetCompanyProfileService(IFinnhubRepository finnhubRepository, ILogger<FinnhubGetCompanyProfileService> logger)
    {
      _finnhubRepository = finnhubRepository;
      _logger = logger;
    }

    public async Task<Dictionary<string, object>?> GetCompanyProfile(string stockSympol)
    {
      _logger.LogInformation("GetCompanyProfile method of FinnhubService invoked at {DT}", DateTime.UtcNow.ToLongTimeString());
      Dictionary<string, object>? dict;
      using (Operation.Time("GetCompanyProfile"))
      {
        dict = await _finnhubRepository.GetCompanyProfile(stockSympol);
      }
      return dict;
    }
  }
}
