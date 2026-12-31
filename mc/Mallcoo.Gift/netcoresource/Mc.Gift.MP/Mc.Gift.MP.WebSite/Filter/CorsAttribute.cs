using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Gift.MP.WebSite.Filter
{
    public class CorsAttribute : ActionFilterAttribute, IActionFilter
    {
        private string ALLOW_DOMAIN = "mallcoo.cn";
        public CorsAttribute()
        {
            
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var context = new HttpContextWrapper(System.Web.HttpContext.Current);

            var request = context.Request;
            var response = context.Response;

            if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(ALLOW_DOMAIN))
            {
                response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin"));
                response.Headers.Add("Access-Control-Allow-Credentials", "true");
            }

            base.OnActionExecuting(filterContext);
        }
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            base.OnResultExecuting(filterContext);
        }
    }
}