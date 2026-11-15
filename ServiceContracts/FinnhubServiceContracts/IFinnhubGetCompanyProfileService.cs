using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.FinnhubServiceContracts
{
  public interface IFinnhubGetCompanyProfileService
  {
    Task<Dictionary<string, object>?> GetCompanyProfile(string stockSympol);
  }
}
