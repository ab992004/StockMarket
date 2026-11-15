using Entities;
using Microsoft.Extensions.Logging;
using RepositroyContracts;
using Serilog;
using SerilogTimings;
using ServiceContracts.DTO;
using ServiceContracts.StocksServiceContracts;
using Services.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.StocksService
{
  public class StocksSellOrderService : IStocksSellOrderService
  {
    private readonly IStocksRepository _stocksRepository;
    /// <summary>
    /// Constructor of StocksService class that executes when a new object is created for the class
    /// </summary>
    public StocksSellOrderService(IStocksRepository stocksRepository)
    {
      _stocksRepository = stocksRepository;
    }
    public async Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest)
    {
      if (sellOrderRequest is null) throw new ArgumentNullException("SellOrderRequest can't be null");
      ValidationHelper.ModelValidation(sellOrderRequest);
      SellOrder sellOrder = sellOrderRequest.ToSellOrder();
      sellOrder.SellOrderID = Guid.NewGuid();
      await _stocksRepository.AddSellOrder(sellOrder);
      return sellOrder.ToSellOrderResponse();
    }
    public async Task<List<SellOrderResponse>> GetSellOrders()
    {
      List<SellOrder> sellOrders = await _stocksRepository.GetSellOrders();
      
      return sellOrders.OrderByDescending(temp => temp.DateAndTimeOfOrder).Select(temp => temp.ToSellOrderResponse()).ToList();
    }
  }
}
