using Mallcoo.Core.Util;
using Mc.MPUserIdentity.ContractModel.Log;
using Mc.MPUserIdentity.OAuthService.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Filters
{
    /// <summary>
    /// 日志过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class OperateLogAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 执行操作方法后调用
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            CMSInterfaceCall cms = new CMSInterfaceCall();
            cms.SystemName = "SP_第三方授权登录UI";
            cms.InterfaceUrl = filterContext.HttpContext.Request.Url.AbsoluteUri;
            cms.HttpMethod = filterContext.HttpContext.Request.HttpMethod;
            System.Collections.Specialized.NameValueCollection requestForm = filterContext.HttpContext.Request.Form;
            try
            {
                cms.InterfaceForm = HttpUtility.UrlDecode(filterContext.HttpContext.Request.Form.ToString());
            }
            catch
            {
                cms.InterfaceForm = "";
            }

            cms.InterfaceQueryString = HttpUtility.UrlDecode(filterContext.HttpContext.Request.QueryString.ToString());
            cms.InterfaceType = string.Format("{0}_{1}", filterContext.ActionDescriptor.ControllerDescriptor.ControllerName, filterContext.ActionDescriptor.ActionName);
            cms.Ip = Common.GetIP();
            cms.Version = filterContext.HttpContext.Request.Browser.Version;
            cms.Platform = filterContext.HttpContext.Request.Browser.Platform.ToString();
            cms.Browser = filterContext.HttpContext.Request.Browser.Browser;
            cms.IsMobileDevice = filterContext.HttpContext.Request.Browser.IsMobileDevice;
            cms.UserAgent = filterContext.HttpContext.Request.UserAgent;

            if (filterContext.Exception != null)
            {
                cms.IsException = true;
                cms.InterfaceReturn = filterContext.Exception.ToString();
            }
            else
            {
                if (filterContext.Result.GetType().Name == "JsonResult")
                {
                    var obj = ((System.Web.Mvc.JsonResult)filterContext.Result).Data;
                    cms.InterfaceReturn = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
                    var success = obj.GetType().GetProperty("success") != null ? obj.GetType().GetProperty("success") : obj.GetType().GetProperty("IsSuccess");
                    if (success != null)
                    {
                        var value = success.GetValue(obj, null).ToString();
                        if (string.Equals(value, "True"))
                        {
                            cms.InterfaceReturnCode = 1;
                            cms.IsSuccess = true;
                        }
                    }
                }
                else
                {
                    cms.InterfaceReturn = filterContext.Result.GetType().ToString();
                    cms.InterfaceReturnCode = 1;
                    cms.IsSuccess = true;
                }
                //添加日志到消息队列
                RabbitMQClientManager.rabbitMQClientHelper.EnqueueAysnc<CMSInterfaceCall>("SP_Mallcoo.WebInfo", cms);
            }

            base.OnActionExecuted(filterContext);
        }
    }
}