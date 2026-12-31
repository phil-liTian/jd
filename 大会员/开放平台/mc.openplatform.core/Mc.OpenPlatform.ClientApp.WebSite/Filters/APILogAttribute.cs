using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 自定义日志记录
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class APILogAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();

        /// <summary>
        /// 进入处理
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ////请求接口的域名            
            //var host = filterContext.HttpContext.Request.Headers.Get("REMOTE-HOST");
            
            //var apiLog = new Entity.Log.APILog();
            //apiLog.APIName = filterContext.HttpContext.Request.Path;
            //apiLog.Context = "";
            //apiLog.RequestHost = host;
            //apiLog.Sign = string.Empty;
   
            //apiLog.AppID = appID;
            //apiLog.PublicKey = publicKey;
            //logService.AddAPILog(apiLog).Wait();

            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 返回处理
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
        }
    }
}