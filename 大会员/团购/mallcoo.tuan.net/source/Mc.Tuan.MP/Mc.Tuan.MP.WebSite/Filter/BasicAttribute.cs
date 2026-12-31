using Mc.Tuan.MP.WebSite.Controllers;
using Mc.Tuan.MP.WebSite.Util;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Filter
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


            var control = filterContext.Controller as BaseController;

            var ViewBag = control.ViewBag;

            //获取登录用户
            //control.currentUser = CheckLoginUtil.GetLoginUser();

            #region 登录验证

            if (control.Identity.CMSUser== null)
            {
                var callbackUrl = WebConfig.Site_Passport + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + filterContext.HttpContext.Request.GetEncodedPathAndQuery().Substring(1));
                filterContext.Result = new RedirectResult(callbackUrl);
            }
            else
            {
                ViewBag.user = control.Identity.CMSUser;
            }

            #endregion 

        }
    }
}