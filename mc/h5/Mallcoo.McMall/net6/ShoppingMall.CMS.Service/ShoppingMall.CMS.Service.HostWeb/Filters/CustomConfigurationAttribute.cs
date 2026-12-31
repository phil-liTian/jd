using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.CMS.Service.HostWeb.Controllers;
using ShoppingMall.Web.Util;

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
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            if (actionContext.Controller is BaseApiController)
            {
                Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();

                if (string.IsNullOrEmpty(Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token))
                {
                    var controller = actionContext.Controller as BaseApiController;

                    string querystring = actionContext.HttpContext.Request.QueryString.Value?? "";
                    string baseUrl = null;
                    var dataDict = ShoppingMall.Web.Util.Common.GetUrlParams(querystring, out baseUrl);
                    Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token = dataDict.GetValue("_token");
                }
            }
            base.OnActionExecuting(actionContext);
        }

        /// <summary>
        /// OnActionExecuted
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(ActionExecutedContext actionExecutedContext)
        {
            base.OnActionExecuted(actionExecutedContext);
        }
    }
}
