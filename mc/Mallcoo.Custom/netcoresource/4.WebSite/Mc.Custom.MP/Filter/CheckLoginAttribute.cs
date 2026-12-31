using Mc.Custom.MP.Util;
using Mc.MPUserIdentity.AuthService.Client.Mvc;

namespace Mc.Custom.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        //TODO:isCrossDomain被我修改为true
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10)
            : base(WebConfig.SiteDomain_Login, WebConfig.SiteDomain_Current, callbackUrl, true, order)
        {

        }
    }
}