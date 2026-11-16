using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.FinnhubServiceContracts
{
  public interface IFinnhubSearchStocksService
  {
    Task<Dictionary<string, object>?> SearchStocks(string stockSymbolToSearch);
  }
}
