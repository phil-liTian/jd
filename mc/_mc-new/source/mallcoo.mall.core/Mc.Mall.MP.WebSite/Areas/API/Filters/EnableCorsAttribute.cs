using Mc.Mall.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// API跨域请求
    /// </summary>
    public class EnableCorsAttribute : ActionFilterAttribute
    {
        private const string REFERER = "Referer";


        /// <summary>
        /// OnActionExecuted
        /// </summary>
        /// <param name="OnActionExecuting"></param>
        public override void OnActionExecuted(ActionExecutedContext httpActionExecutedContext)
        {
            string origin = httpActionExecutedContext.HttpContext.Request.Headers["Origin"];
            if (!string.IsNullOrEmpty(origin))
            {
                if (CommonBLL.IsMPOrigin(origin))
                {
                    httpActionExecutedContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", origin.Replace(".cn/", ".cn"));
                    httpActionExecutedContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    httpActionExecutedContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Methods", "*");
                    httpActionExecutedContext.HttpContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                }
            }

        }


    }
}