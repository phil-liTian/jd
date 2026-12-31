using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Net.Http;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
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
        //public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        //{
        //    if (actionContext.ControllerContext.Controller is BaseApiController)
        //    {
        //        var controller = actionContext.ControllerContext.Controller as BaseApiController;

        //        string querystring = actionContext.ControllerContext.Request.RequestUri.Query;
        //        string baseUrl = null;
        //        var dataDict = Common.GetUrlParams(querystring, out baseUrl);
        //        string token = dataDict.GetValue("_token");
        //        long mid = Convert.ToInt64(dataDict.GetValue("_mid"));
        //        controller.MallID = mid > 0 ? mid : 1;
        //        controller.Token = token;
        //    }

        //    base.OnActionExecuting(actionContext);
        //}

        /// <summary>
        /// OnActionExecuted
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            if (actionExecutedContext.Exception != null)
            {
                if (actionExecutedContext.Exception is MustLoginException)
                {
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.MustLogin());
                }
            }
            base.OnActionExecuted(actionExecutedContext);
        }

    }
}
