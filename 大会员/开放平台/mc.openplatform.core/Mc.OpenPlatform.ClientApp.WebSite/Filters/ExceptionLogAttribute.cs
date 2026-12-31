using Mc.OpenPlatform.ClientApp.WebSite.Core;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 异常持久化
    /// </summary>
    public class ExceptionLogAttribute : ExceptionFilterAttribute
    {
        #region 初始化

        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();

        #endregion

        /// <summary>
        /// 触发异常时调用的方法
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnException(ExceptionContext filterContext)
        {
            var LogTraceID = filterContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.Mc_LogTraceID));

            string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}<br>异常目录：{4}<br>异常文件：{5}", filterContext.Exception.GetType().Name, filterContext.Exception.Message, filterContext.Exception.TargetSite, filterContext.Exception.Source, filterContext.RouteData.Values["controller"]?.ToString(), filterContext.RouteData.Values["action"]?.ToString());
            var apiLog = new Entity.Log.APILog();
            apiLog.Context = message;
            apiLog.TraceID = LogTraceID;
            apiLog.IsError = true;
            logService.AddAPILog(apiLog).Wait();
            base.OnException(filterContext);
        }
    }
}