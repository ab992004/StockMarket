using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.StocksServiceContracts
{
  public interface IStocksBuyOrderService
  {
    Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest);

    Task<List<BuyOrderResponse>> GetBuyOrders();
  }
}
