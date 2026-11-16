using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.FinnhubServiceContracts
{
  public interface IFinnhubGetStocksService
  {
    Task<List<Dictionary<string, string>>?> GetStocks();
  }
}
