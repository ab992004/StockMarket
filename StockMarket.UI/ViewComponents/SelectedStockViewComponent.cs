using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServiceContracts;
using ServiceContracts.FinnhubServiceContracts;

namespace StockMarket.ViewComponents
{
  public class SelectedStockViewComponent : ViewComponent
  {
    private readonly TradingOptions _tradingOptions;
    private readonly IFinnhubGetCompanyProfileService _finnhubGetCompanyProfileService;
    private readonly IFinnhubGetStockPriceQuoteService _finnhubGetStockPriceQuoteService;
    private readonly IConfiguration _configuration;


    /// <summary>
    /// Constructor for TradeController that executes when a new object is created for the class
    /// </summary>
    /// <param name="tradingOptions">Injecting TradeOptions config through Options pattern</param>
    /// <param name="stocksService">Injecting StocksService</param>
    /// <param name="finnhubService">Injecting FinnhubService</param>
    /// <param name="configuration">Injecting IConfiguration</param>
    public SelectedStockViewComponent(IOptions<TradingOptions> tradingOptions, IFinnhubGetStockPriceQuoteService finnhubGetStockPriceQuoteService, IFinnhubGetCompanyProfileService finnhubGetCompanyProfileService, IConfiguration configuration)
    {
      _tradingOptions = tradingOptions.Value;
      _finnhubGetCompanyProfileService = finnhubGetCompanyProfileService;
      _finnhubGetStockPriceQuoteService = finnhubGetStockPriceQuoteService;
      _configuration = configuration;
    }

    public async Task<IViewComponentResult> InvokeAsync(string? stockSymbol)
    {
      Dictionary<string, object>? companyProfileDict = null;

      if (stockSymbol != null)
      {
        companyProfileDict = await _finnhubGetCompanyProfileService.GetCompanyProfile(stockSymbol);
        var stockPriceDict = await _finnhubGetStockPriceQuoteService.GetStockPriceQuote(stockSymbol);
        if (stockPriceDict != null && companyProfileDict != null)
        {
          companyProfileDict.Add("price", stockPriceDict["c"]);
        }
      }

      if (companyProfileDict != null && companyProfileDict.ContainsKey("logo"))
        return View(companyProfileDict);
      else
        return Content("");
    }
  }
}