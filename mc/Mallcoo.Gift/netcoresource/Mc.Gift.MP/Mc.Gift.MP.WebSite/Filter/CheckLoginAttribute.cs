
using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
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

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }
        
    }
}