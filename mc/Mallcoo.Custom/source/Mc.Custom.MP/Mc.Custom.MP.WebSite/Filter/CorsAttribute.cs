using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Filter
{
    public class CorsAttribute : ActionFilterAttribute, IActionFilter
    {
        private string regex = "";
        public CorsAttribute(string regex)
        {
            this.regex = regex;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //验证域
            var origin = filterContext.HttpContext.Request.Headers.Get("Origin");
            if ((!string.IsNullOrWhiteSpace(origin)) && Regex.IsMatch(origin, regex))
            {
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin ", origin);
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type,Accept,X-Requested-With");
                filterContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,PUT,POST,DELETE,OPTIONS");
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