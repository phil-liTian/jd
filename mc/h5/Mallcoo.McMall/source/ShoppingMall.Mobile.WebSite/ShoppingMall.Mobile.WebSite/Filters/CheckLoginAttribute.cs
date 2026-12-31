using ShoppingMall.Mobile.WebSite.Controllers;
using ShoppingMall.Mobile.WebSite.Core;
using ShoppingMall.Mobile.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ShoppingMall.Mobile.WebSite.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public sealed class CheckLoginAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        public CheckLoginAttribute(string callbackUrl = null)
        {
            CallbackUrl = callbackUrl;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is BaseController)
            {
                var controller = filterContext.Controller as BaseController;

                if (!controller.IsLogin())
                {
                    if (controller.Request.IsAjaxRequest())
                    {
                        filterContext.Result = new JsonDataResult<string>() { Code = 6001, Message = "用户未登录或身份失效", Data = controller.GetLoginUrl() };
                    }
                    else
                    {
                        filterContext.Result = controller.RedirectLogin();
                    }

                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
