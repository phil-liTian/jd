using Mc.ClientUser.MP.Business.DevConfig;
using Mc.ClientUser.MP.WebSite.Controllers;
using Mc.ClientUser.MP.WebSite.Extensions;
using Mc.ClientUser.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Mc.ClientUser.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class CheckDevConfigAttribute : ActionFilterAttribute
    {
        public bool AdminOnly { get; set; }
        public string Tool { get; set; }

        public CheckDevConfigAttribute()
        {
            Order = 12;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var identity = context.HttpContext.RequestServices.GetRequiredService<IDevConfigIdentityProvider>();
            var business = context.HttpContext.RequestServices.GetRequiredService<DevConfigPermissionBusiness>();
            var user = identity.GetCurrentUser();
            var access = await business.GetAccessAsync(user, user != null && identity.HasMpPermission());
            var isIndex = context.ActionDescriptor is ControllerActionDescriptor action
                && action.ControllerTypeInfo.AsType() == typeof(DevConfigController)
                && action.MethodInfo.Name == nameof(DevConfigController.Index);
            if (!access.CanEnter || (AdminOnly && !access.IsAdministrator)
                || (!isIndex && !string.IsNullOrEmpty(Tool) && !access.HasTool(Tool)))
            {
                Deny(context, AdminOnly ? "只有配置管理员可以管理账号授权" : "无研发工具权限，请联系配置管理员授权，并确认已有 MP 权限");
                return;
            }
            context.HttpContext.Items[nameof(DevConfigAccess)] = access;
            if (context.Controller is BaseController controller) controller.ViewBag.DevConfigAccess = access;
            await next();
        }

        private static void Deny(ActionExecutingContext context, string message)
        {
            if (context.HttpContext.Request.IsAjaxRequest())
            {
                context.Result = new JsonResult(new { success = false, msg = message, err = message }) { StatusCode = 403 };
                return;
            }

            context.Result = new ContentResult { Content = message, StatusCode = 403 };
        }
    }
}
