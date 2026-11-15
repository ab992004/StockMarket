using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Rotativa.AspNetCore;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.FinnhubServiceContracts;
using ServiceContracts.StocksServiceContracts;
using Services;
using StockMarket.Filters.ActionFilters;
using StockMarket.Models;
using System.Globalization;

namespace StockMarket.Controllers
{

  [Route("[controller]")]
  public class TradeController : Controller
  {
    private readonly TradingOptions _tradingOptions;
    private readonly IStocksBuyOrderService _stocksBuyOrderService;
    private readonly IStocksSellOrderService _stocksSellOrderService;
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
    public TradeController(IOptions<TradingOptions> tradingOptions,IFinnhubGetCompanyProfileService finnhubGetCompanyProfileService,IFinnhubGetStockPriceQuoteService finnhubGetStockPriceQuoteService, IStocksBuyOrderService stocksBuyOrderService, IStocksSellOrderService stocksSellOrderService, IConfiguration configuration)
    {
      _tradingOptions = tradingOptions.Value;
      _stocksBuyOrderService = stocksBuyOrderService;
      _stocksSellOrderService = stocksSellOrderService;
      _finnhubGetCompanyProfileService = finnhubGetCompanyProfileService;
      _finnhubGetStockPriceQuoteService = finnhubGetStockPriceQuoteService;
      _configuration = configuration;
    }


    [Route("[action]/{stockSymbol}")]
    [Route("~/[controller]/{stockSymbol}")]
    public async Task<IActionResult> Index(string stockSymbol)
    {
      //reset stock symbol if not exists
      if (string.IsNullOrEmpty(stockSymbol))
        stockSymbol = "MSFT";


      //get company profile from API server
      Dictionary<string, object>? companyProfileDictionary = await _finnhubGetCompanyProfileService.GetCompanyProfile(stockSymbol);

      //get stock price quotes from API server
      Dictionary<string, object>? stockQuoteDictionary = await _finnhubGetStockPriceQuoteService.GetStockPriceQuote(stockSymbol);


      //create model object
      StockTrade stockTrade = new StockTrade() { StockSymbol = stockSymbol };

      //load data from finnHubService into model object
      if (companyProfileDictionary != null && stockQuoteDictionary != null)
      {
        stockTrade = new StockTrade() { StockSymbol = companyProfileDictionary["ticker"].ToString(), StockName = companyProfileDictionary["name"].ToString(), Quantity = _tradingOptions.DefaultOrderQuantity ?? 0, Price = Convert.ToDouble(stockQuoteDictionary["c"].ToString()) };
      }

      //Send Finnhub token to view
      ViewBag.FinnhubToken = _configuration["FinnhubToken"];

      return View(stockTrade);
    }


    [Route("[action]")]
    [HttpPost]
    [TypeFilter(typeof(CreateOrderActionFilter))]
    public async Task<IActionResult> BuyOrder(BuyOrderRequest orderRequest)
    {
      //invoke service method
      BuyOrderResponse buyOrderResponse = await _stocksBuyOrderService.CreateBuyOrder(orderRequest);

      return RedirectToAction(nameof(Orders));
    }


    [Route("[action]")]
    [HttpPost]
    [TypeFilter(typeof(CreateOrderActionFilter))]
    public async Task<IActionResult> SellOrder(SellOrderRequest orderRequest)
    {
      //invoke service method
      SellOrderResponse sellOrderResponse = await _stocksSellOrderService.CreateSellOrder(orderRequest);

      return RedirectToAction(nameof(Orders));
    }


    [Route("[action]")]
    public async Task<IActionResult> Orders()
    {
      //invoke service methods
      List<BuyOrderResponse> buyOrderResponses = await _stocksBuyOrderService.GetBuyOrders();
      List<SellOrderResponse> sellOrderResponses = await _stocksSellOrderService.GetSellOrders();

      //create model object
      Orders orders = new Orders() { BuyOrders = buyOrderResponses, SellOrders = sellOrderResponses };

      ViewBag.TradingOptions = _tradingOptions;

      return View(orders);
    }


    [Route("[action]")]
    public async Task<IActionResult> OrdersToPDF()
    {
      List<BuyOrderResponse> buyOrders = await _stocksBuyOrderService.GetBuyOrders();
      List<SellOrderResponse> sellOrders = await _stocksSellOrderService.GetSellOrders();
      Orders orders = new Orders()
      {
        BuyOrders = buyOrders,
        SellOrders = sellOrders
      };

      return new ViewAsPdf("OrdersToPDF", orders, ViewData)
      {
        PageMargins = new Rotativa.AspNetCore.Options.Margins()
        {
          Top = 20,
          Bottom = 20,
          Left = 20,
          Right = 20
        },
        PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape
      };
    }


  }
}