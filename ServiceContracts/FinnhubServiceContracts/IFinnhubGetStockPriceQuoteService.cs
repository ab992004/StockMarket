using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.FinnhubServiceContracts
{
  public interface IFinnhubGetStockPriceQuoteService
  {
    Task<Dictionary<string, object>?> GetStockPriceQuote(string stockSympol);
  }
}
