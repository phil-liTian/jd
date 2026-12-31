using Mc.Promotion.MP.WebSite.Controllers;
using Mc.Promotion.MP.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Promotion.MP.WebSite.Filters
{
    /// <summary>
    /// 基本过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class BasicAttribute : ActionFilterAttribute
    {

        public BasicAttribute()
        {
            Order = 11;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            var ViewBag = filterContext.Controller.ViewBag;

            var control = filterContext.Controller as BaseController;

            //获取登录用户
            control.currentUser = CheckLoginUtil.GetLoginUser();

            #region 登录验证

            if (control.currentUser == null)
            {
                var callbackUrl = WebConfig.Site_Passport + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + filterContext.HttpContext.Request.RawUrl.Substring(1));
                filterContext.Result = new RedirectResult(callbackUrl);
            }
            else
            {
                ViewBag.user = control.currentUser;
            }

            #endregion 

        }
    }
}