using Mallcoo.Core.Util;
using Mc.OpenPlatform.ContractModel.Log;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Models;
using Mc.Shared.Tools.DataConvertHandler;
using Mc.Shared.Tools.String;
using Newtonsoft.Json;
using Raven.Serializer;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Areas.Api.Filters
{
    /// <summary>
    /// 日志过滤器
    /// </summary>
    public class OperateLogAttribute : ActionFilterAttribute
    {

        private static IDataSerializer iSerializer = SerializerFactory.Create(SerializerType.NewtonsoftJson);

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
            cms.SystemName = "SP_Lapp第三方授权登录接口";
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
            WebApplication wa = (WebApplication)HttpContext.Current.Items["__WA"];
            cms.SystemName = "SP_Lapp第三方授权登录接口";
            cms.InterfaceUrl = HttpContext.Current.Request.Url.AbsoluteUri;
            cms.HttpMethod = HttpContext.Current.Request.HttpMethod;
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
            if (actionExecutedContext.Response == null)
            {
                return;
            }

            //byte[] data = iSerializer.Serialize((actionExecutedContext.Response.Content as ObjectContent).Value);
            string data = Newtonsoft.Json.JsonConvert.SerializeObject((actionExecutedContext.Response.Content as ObjectContent).Value);
            if (wa == null)
            {
                //actionExecutedContext.Response.Content = new ByteArrayContent(data);
                actionExecutedContext.Response.Content = new StringContent(data);
            }
            else
            {
                //actionExecutedContext.Response.Content = new ByteArrayContent(EncryptAndDecryption.DesEncrypt(data, wa.PrivateKey));
                actionExecutedContext.Response.Content = new StringContent(EncryptAndDecryption.DesEncrypt2(data, wa.PrivateKey));
            }

            //删除HttpContext里面的临时数据
            System.Web.HttpContext.Current.Items.Remove("CMSIC");
            //添加日志到消息队列
            RabbitMQClientManager.rabbitMQClientHelper.EnqueueAysnc<CMSInterfaceCall>("SP_Mallcoo.WebInfo", cms);

            base.OnActionExecuted(actionExecutedContext);
        }
    }
}