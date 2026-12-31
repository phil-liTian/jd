using ShoppingMall.CMS.Service.HostWeb.Controllers;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CustomConfigurationAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomConfigurationAttribute()
            : base()
        {

        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        {
            if (actionContext.ControllerContext.Controller is BaseApiController)
            {

                Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();

                if (string.IsNullOrEmpty(Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token))
                {
                    var controller = actionContext.ControllerContext.Controller as BaseApiController;

                    string querystring = actionContext.ControllerContext.Request.RequestUri.Query;
                    string baseUrl = null;
                    var dataDict = Common.GetUrlParams(querystring, out baseUrl);
                    Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token = dataDict.GetValue("_token");
                }
            }

            base.OnActionExecuting(actionContext);
        }

        /// <summary>
        /// OnActionExecuted
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            base.OnActionExecuted(actionExecutedContext);
        }
    }
}
