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
  public class StocksBuyOrderService : IStocksBuyOrderService
  {
    private readonly IStocksRepository _stocksRepository;
    /// <summary>
    /// Constructor of StocksService class that executes when a new object is created for the class
    /// </summary>
    public StocksBuyOrderService(IStocksRepository stocksRepository)
    {
      _stocksRepository = stocksRepository;
    }
    public async Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
    {
      if (buyOrderRequest is null) throw new ArgumentNullException("BuyOrderRequest can't be null");
      ValidationHelper.ModelValidation(buyOrderRequest);
      BuyOrder buyOrder = buyOrderRequest.ToBuyOrder();
      buyOrder.BuyOrderID = Guid.NewGuid();
      await _stocksRepository.AddBuyOrder(buyOrder);

      return buyOrder.ToBuyOrderResponse();
    }

    public async Task<List<BuyOrderResponse>> GetBuyOrders()
    {
      List<BuyOrder> buyOrders = await _stocksRepository.GetBuyOrders();
      
      return buyOrders.OrderByDescending(temp => temp.DateAndTimeOfOrder).Select(temp => temp.ToBuyOrderResponse()).ToList();
    }
  }
}
