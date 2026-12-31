using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.Web.Util;

namespace Mc.OpenPlatform.ClientApp.WebApi.Filters
{
    /// <summary>
    /// 全局异常持久化
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class CustomConfigAttribute : ActionFilterAttribute, IActionFilter
    {
        #region 类初始化

        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();

        #endregion

        public override async Task OnActionExecutionAsync(ActionExecutingContext actionExecutedContext, ActionExecutionDelegate next)
        {
            var resultContext = await next();
            await OnActionExecutedAsync(resultContext);
        }
        private async Task OnActionExecutedAsync(ActionExecutedContext actionExecutedContext)
        {
            if (actionExecutedContext.Exception != null)
            {
                //日志追踪ID
                var LogTraceID = string.Empty;
                if (actionExecutedContext.HttpContext.Request.Headers.ContainsKey(nameof(WebConfig.Mc_LogTraceID)))
                {
                    LogTraceID = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.Mc_LogTraceID)).ToList()[0];
                }
                //取得应用ID
                var appID = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.AppID)).ToList()[0].Trim();
                //取得公钥
                var publicKey = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.PublicKey)).ToList()[0].Trim();
                //时间戳
                var timeStamp = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.TimeStamp)).ToList()[0].Trim();
                //签名字符串
                var sign = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.Sign)).ToList()[0].Trim();

                string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}", actionExecutedContext.Exception.GetType().Name, actionExecutedContext.Exception.Message, actionExecutedContext.Exception.TargetSite, actionExecutedContext.Exception.Source);
                var apiLog = new Entity.Log.APILog();
                apiLog.Context = message;
                apiLog.TraceID = LogTraceID;
                apiLog.IsError = true;
                apiLog.Sign = sign;
                apiLog.TimeStamp = timeStamp;
                apiLog.AppID = appID;
                apiLog.PublicKey = publicKey;
                await logService.AddAPILog(apiLog);
            }

        }
    }
}
