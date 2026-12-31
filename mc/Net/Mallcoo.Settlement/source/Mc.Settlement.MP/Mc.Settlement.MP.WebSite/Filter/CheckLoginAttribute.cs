using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Settlement.MP.WebSite.Filter
{
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        private static string siteDomainCurrent = ConfigurationManager.AppSettings["SiteDomain_Current"].ToString();
        private static string siteDomainPassport = ConfigurationManager.AppSettings["SiteDomain_Passport"].ToString();
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
        : base(siteDomainPassport, siteDomainCurrent, callbackUrl, true, order)
        {

        }
    }
}