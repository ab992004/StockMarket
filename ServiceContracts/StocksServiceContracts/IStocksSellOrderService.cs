using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.StocksServiceContracts
{
  public interface IStocksSellOrderService
  {
    Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest);
    Task<List<SellOrderResponse>> GetSellOrders();
  }
}
