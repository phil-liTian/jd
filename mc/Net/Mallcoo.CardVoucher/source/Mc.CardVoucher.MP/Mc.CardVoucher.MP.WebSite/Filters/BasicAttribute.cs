using System.Web;
using Mc.CardVoucher.MP.WebSite.Controllers;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.MP.WebSite.Filters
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
            var ViewBag = control?.ViewBag;

            //获取登录用户
            control.currentUser = CheckLoginUtil.GetLoginUser();

            #region 登录验证

            if (control.currentUser == null)
            {               
                var callbackUrl = WebConfig.Site_Passport + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + filterContext.HttpContext.Request.GetEncodedPathAndQuery()?.TrimStart('/'));
                filterContext.Result = new RedirectResult(callbackUrl);
            }else
            {
                ViewBag.user = control.currentUser;
            }

            #endregion 

        }
    }
}