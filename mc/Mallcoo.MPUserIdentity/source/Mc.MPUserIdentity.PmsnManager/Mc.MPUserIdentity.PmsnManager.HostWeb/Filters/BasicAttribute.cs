using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Filters
{
    /// <summary>
    /// 基本过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class BasicAttribute : ActionFilterAttribute
    {
        Business.SPMallBiz spmallBiz = new Business.SPMallBiz();

        public BasicAttribute()
        {
            Order = 11;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            var controller = filterContext.Controller as BaseController;

            if (controller.Identity.CMSUser == null)
            {
                filterContext.Result = controller.RedirectLogin();
            }
            else
            {
                controller.ViewBag.user = controller.Identity.CMSUser;

                #region （菜单选中)
                //获得当前URL的Controller和Action
                string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
                string actionName = filterContext.ActionDescriptor.ActionName;

                controller.ViewBag.url = string.Format("/{0}/{1}", controllerName, actionName);

                controller.ViewBag.theme = controller.Identity.IsMallPlatform ? "default" : "darkblue";
                #endregion
            }
            base.OnActionExecuting(filterContext);
        }
    }
}