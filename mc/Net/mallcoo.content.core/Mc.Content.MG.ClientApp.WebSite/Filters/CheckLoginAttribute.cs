
using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mallcoo.AspNetCore.MP;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Content.MG.ClientApp.WebSite.Filters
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
            string token = filterContext.HttpContext.Request.Cookies["mp_session"];
            if (!string.IsNullOrEmpty(token) && !Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.TokenIsEffective(token))
            {
                var callBackUrl = WebConfig.SiteDomain_Current + (filterContext.HttpContext.Request.Path+filterContext.HttpContext.Request.QueryString).Substring(1);
                filterContext.Result = new RedirectResult(WebConfig.SiteDomain_Login + "?callBackUrl=" + System.Web.HttpUtility.UrlEncode(callBackUrl));
                return;
            }
            base.OnActionExecuting(filterContext);
        }
        
    }
}