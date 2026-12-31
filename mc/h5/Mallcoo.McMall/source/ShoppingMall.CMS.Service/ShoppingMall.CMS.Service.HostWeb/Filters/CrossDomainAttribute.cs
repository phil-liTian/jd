using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 支持跨域访问，目前是给猫管家调用
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CrossDomainAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 允许跨域的域名
        /// </summary>
        private const string ALLOW_DOMAIN = "mallcoo.cn";

        /// <summary>
        /// 支持跨域
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            var context = new HttpContextWrapper(HttpContext.Current);

            var request = context.Request;
            var response = context.Response;

            if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(ALLOW_DOMAIN))
            {
                response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin")??"*");
                response.Headers.Add("Access-Control-Allow-Credentials", "true");
            }

            base.OnActionExecuting(actionContext);
        }

        //public override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    var request = filterContext.HttpContext.Request;
        //    var response = filterContext.HttpContext.Response;

        //    if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(ALLOW_DOMAIN))
        //    {
        //        response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin"));
        //        response.Headers.Add("Access-Control-Allow-Credentials", "true");
        //    }

        //    base.OnActionExecuting(filterContext);
        //}
    }
}