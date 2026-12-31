using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Mc.Mall.MP.WebSite.Util;

namespace Mc.Mall.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// API跨域请求
    /// </summary>
    public class EnableCorsAttribute : ActionFilterAttribute
    {
        private const string REFERER = "Referer";
        private const string ORIGIN = "Origin";


        /// <summary>
        /// OnActionExecuted
        /// </summary>
        /// <param name="OnActionExecuting"></param>
        public override void OnActionExecuted(HttpActionExecutedContext httpActionExecutedContext)
        {
            if (httpActionExecutedContext.Request.Headers.Contains(REFERER))
            {
                string origin = httpActionExecutedContext.Request.Headers.GetValues(REFERER).FirstOrDefault();
                if (!string.IsNullOrEmpty(origin))
                {
                    if (CommonBLL.IsMPOrigin(origin))
                    {
                        httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", origin.Replace(".cn/", ".cn"));
                        httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
                        httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Methods", "*");
                        httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                    }
                }
            }
            //if (httpActionExecutedContext.Request.Headers.Contains(ORIGIN))
            //{
            //    string origin = httpActionExecutedContext.Request.Headers.GetValues(ORIGIN).FirstOrDefault();
            //    if (!string.IsNullOrEmpty(origin))
            //    {
            //        if (CommonBLL.IsMPOrigin(origin))
            //        {
            //            httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Origin", origin.Replace(".cn/", ".cn"));
            //            httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Credentials", "true");
            //            httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Methods", "*");
            //            httpActionExecutedContext.Response.Headers.Add("Access-Control-Allow-Headers", "*");
            //        }
            //    }
            //}

        }


    }
}