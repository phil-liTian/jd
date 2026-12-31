using Mc.Mall.ClientApp.WebSite.Controllers;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 验证用户登录状态
    /// </summary>
    public class CheckLoginAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 验证用户登录状态
        /// </summary>
        /// <param name="isCheckMobi">是否验证手机(如果没有手机号，跳绑定手机号的页面)</param>
        public CheckLoginAttribute()
        {
            Order = 20;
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
                        filterContext.Result = new JsonResult()
                        {
                            Data = new
                            {
                                m = CodeEnum.UserTokenError.GetValue(),
                                e = CodeEnum.UserTokenError.GetDesc(),
                                d = controller.GetLoginUrl()
                            }
                        };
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