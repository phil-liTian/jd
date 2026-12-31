using Mallcoo.AspNetCore.MP;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Settlement.MP.WebSite.Filter
{
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        private static string siteDomainCurrent = ConfigurationManager.AppSettings["SiteDomain_Current"].ToString();
        private static string siteDomainPassport = ConfigurationManager.AppSettings["SiteDomain_Passport"].ToString();
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
        : base(siteDomainPassport, siteDomainCurrent, callbackUrl, true, order)
        {

        }
    }
}