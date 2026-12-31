using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.WebApi.Filters
{
    /// <summary>
    /// 全局异常持久化
    /// </summary>
    public class ExceptionLogAttribute : ExceptionFilterAttribute,IAsyncExceptionFilter
    {
        #region 类初始化

        /// <summary>
        /// 日志服务
        /// </summary>
        private static APILogService logService = new APILogService();

        #endregion

        #region 重写基类的异常处理方法

        /// <summary>
        /// 重写基类的异常处理方法
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task OnExceptionAsync(ExceptionContext actionExecutedContext)
        {
            //日志追踪ID
            var LogTraceID = string.Empty;
            if (actionExecutedContext.HttpContext.Request.Headers.ContainsKey(nameof(WebConfig.Mc_LogTraceID)))
            {
                LogTraceID = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.Mc_LogTraceID)).ToList()[0];
            }

            //基础信息
            var configValue = string.Empty;
            if (actionExecutedContext.HttpContext.Request.Headers.ContainsKey(nameof(WebConfig.BasicInfo)))
            {
                configValue = actionExecutedContext.HttpContext.Request.Headers.GetValue(nameof(WebConfig.BasicInfo)).ToList()[0];
            }
            //var config = Newtonsoft.Json.JsonConvert.DeserializeObject<CheckAPIAuthority>(configValue);

            string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}", actionExecutedContext.Exception.GetType().Name, actionExecutedContext.Exception.Message, actionExecutedContext.Exception.TargetSite, actionExecutedContext.Exception.Source);
            var apiLog = new Entity.Log.APILog();
            apiLog.Context = message;
            apiLog.TraceID = LogTraceID;
            apiLog.IsError = true;
            await logService.AddAPILog(apiLog);

            await base.OnExceptionAsync(actionExecutedContext);
        }

        #endregion
    }
}
