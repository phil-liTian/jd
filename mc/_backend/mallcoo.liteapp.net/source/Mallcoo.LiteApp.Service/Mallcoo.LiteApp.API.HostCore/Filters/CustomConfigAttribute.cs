using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace Mallcoo.LiteApp.API.HostCore.Filters
{
    /// <summary>
    /// 全局异常持久化
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class CustomConfigAttribute : ActionFilterAttribute, IActionFilter
    {
        //public override async Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        //{
        //    if (actionExecutedContext.Exception != null)
        //    {
        //        string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}", actionExecutedContext.Exception.GetType().Name, actionExecutedContext.Exception.Message, actionExecutedContext.Exception.TargetSite, actionExecutedContext.Exception.Source);
        //        Mc.Log.Log4Helper.GetInstance.Error_Sys(message, actionExecutedContext.Exception);
        //    }

        //    await base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        //}
    }
}
