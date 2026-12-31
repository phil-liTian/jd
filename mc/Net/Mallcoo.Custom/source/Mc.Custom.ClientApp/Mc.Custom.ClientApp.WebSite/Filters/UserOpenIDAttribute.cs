using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Filters
{
    /// <summary>
    /// oauth2 获取微信用户信息
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class UserOpenIDAttribute : ActionFilterAttribute
    {
        public UserOpenIDAttribute()
        {
            Order = 20;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // 微信
            if (!filterContext.HttpContext.Request.IsFromWeiXin() || filterContext.HttpContext.Request.IsAjaxRequest())
            {
                return;
            } 

            var openid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            if (string.IsNullOrEmpty(openid))
            {
                filterContext.Result = new RedirectResult(SiteCommon.GetAcceptWeiXinOpenIDUrl(HttpContextData.MallID));
                return;
            }
            base.OnActionExecuting(filterContext);
        }
    }
}