using Mallcoo.Core.Util;
using Mc.MPUserIdentity.ContractModel.Log;
using Mc.MPUserIdentity.OAuthService.HostWeb.Core;
using Mc.MPUserIdentity.OAuthService.HostWeb.Models;
using Newtonsoft.Json;
using System.Web;
using System.Web.Http.Filters;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Filters
{
    /// <summary>
    /// 日志过滤器
    /// </summary>
    public class OperateLogAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public OperateLogAttribute()
        {
        }

        /// <summary>
        /// 初始化部分日志数据
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        {
            CMSInterfaceCall cms = new CMSInterfaceCall();
            HttpContext httpContext = System.Web.HttpContext.Current;
            cms.SystemName = "SP_第三方授权登录接口";
            cms.InterfaceUrl = actionContext.Request.RequestUri.AbsoluteUri;
            cms.HttpMethod = actionContext.Request.Method.Method;
            try
            {
                cms.InterfaceForm = JsonConvert.SerializeObject((APIParameters)actionContext.ActionArguments["apip"]);
            }
            catch
            {
                cms.InterfaceForm = "";
            }
            cms.InterfaceQueryString = "";
            cms.InterfaceType = string.Format("{0}_{1}", actionContext.ActionDescriptor.ControllerDescriptor.ControllerName, actionContext.ActionDescriptor.ActionName);
            cms.Ip = Common.GetIP();
            cms.Version = httpContext.Request.Browser.Version;
            cms.Platform = httpContext.Request.Browser.Platform.ToString();
            cms.Browser = httpContext.Request.Browser.Browser;
            cms.IsMobileDevice = httpContext.Request.Browser.IsMobileDevice;
            cms.UserAgent = actionContext.Request.Headers.UserAgent.ToString();
            //把临时日志数据存入HttpContext
            System.Web.HttpContext.Current.Items.Add("CMSIC", cms);
            base.OnActionExecuting(actionContext);
        }

        /// <summary>
        /// 新增日志
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            HttpContext httpContext = System.Web.HttpContext.Current;
            CMSInterfaceCall cms = (CMSInterfaceCall)httpContext.Items["CMSIC"];
            if (actionExecutedContext.Exception != null)
            {
                cms.IsException = true;
                cms.InterfaceReturn = actionExecutedContext.Exception.ToString();
            }
            else
            {
                cms.IsSuccess = true;
                cms.InterfaceReturnCode = 1;
                cms.InterfaceReturn = actionExecutedContext.Response.Content.ReadAsStringAsync().Result;
            }
            //删除HttpContext里面的临时数据
            System.Web.HttpContext.Current.Items.Remove("CMSIC");
            //添加日志到消息队列
            RabbitMQClientManager.rabbitMQClientHelper.EnqueueAysnc<CMSInterfaceCall>("SP_Mallcoo.WebInfo", cms);

            base.OnActionExecuted(actionExecutedContext);
        }
    }
}