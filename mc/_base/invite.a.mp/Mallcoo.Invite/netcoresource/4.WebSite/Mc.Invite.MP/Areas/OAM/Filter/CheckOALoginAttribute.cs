using Mc.Invite.MP.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using Org.BouncyCastle.Asn1.Ocsp;
using Mc.Mobile.WebSite.Util;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Hosting;

namespace Mc.Invite.MP.Areas.OAM.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckOALoginAttribute : CheckTokenAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckOALoginAttribute(string callbackUrl = null, int order = 10, bool enable = true)
            : base(WebConfig.SiteDomain_MGJ_Login, WebConfig.SiteDomain_OACurrent, callbackUrl, enable, order)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            if (WebSiteAuth.GetLoginUser() == null)
            {
                var loginUrl = WebConfig.SiteDomain_MGJ_MCLogin;

                // 用户登录失效
                if (request.Headers.TryGetValue("User-Agent", out var userAgentValues))
                {
                    string userAgent = userAgentValues.ToString().ToLower();
                    string host = request.Host.Value;
                    if (userAgent.Contains("wxworklocal") && host.Contains("joycity.mobi"))
                    {
                        loginUrl = WebConfig.SiteDomain_MGJ_Login;
                    }
                }

                filterContext.Result = new RedirectResult(loginUrl + "?tp=1&callbackUrl=" + HttpUtility.UrlEncode(request.GetAbsoluteUri()));

                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
