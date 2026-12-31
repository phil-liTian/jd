using System;
using System.Web;
using System.Web.Http.Filters;
using System.Net.Http;
using Mc.OpenPlatform.ContractModel.Log;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Exceptions;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Filters
{
    /// <summary>
    /// 异常处理
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ExceptionProcessAttribute()
            : base()
        {
        }

        /// <summary>
        /// 结束
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            if (actionExecutedContext.Exception is APICustomException)
            {
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(actionExecutedContext.ActionContext.ActionArguments["result"]);
            }
            else
            {
                HttpContext httpContext = System.Web.HttpContext.Current;
                CMSInterfaceCall cms = (CMSInterfaceCall)httpContext.Items["CMSIC"];
                cms.IsException = true;
                cms.InterfaceReturn = actionExecutedContext.Exception.ToString();
                //删除HttpContext里面的临时数据
                System.Web.HttpContext.Current.Items.Remove("CMSIC");
                //添加日志到消息队列
                RabbitMQClientManager.rabbitMQClientHelper.EnqueueAysnc<CMSInterfaceCall>("SP_Mallcoo.WebInfo", cms);
            }
            base.OnException(actionExecutedContext);
        }
    }
}