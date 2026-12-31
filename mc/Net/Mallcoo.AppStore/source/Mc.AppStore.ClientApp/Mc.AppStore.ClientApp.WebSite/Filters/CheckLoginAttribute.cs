using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System.Web.Mvc;

namespace Mc.AppStore.ClientApp.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckTokenAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool enable = true)
            : base(WebConfig.SiteDomain_Login, WebConfig.SiteDomain_Current, callbackUrl, enable, order)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }

    }
}