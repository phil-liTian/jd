using Mc.ClientUser.Auth.CacheClient;
using Mc.Mobile.API.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserTokenAttribute : ActionFilterAttribute, IActionFilter, IFilterMetadata
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckUserTokenAttribute()
        {
            IsThrowException = true;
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
        //        controller.GetUID();

        //        //actionContext.ActionArguments.Add("", "");
        //    }
        //    base.OnActionExecuting(actionContext);
        //}
        public bool IsThrowException { get; set; }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.Controller is Controllers.BaseApiController)
            {
                var controller = context.Controller as Controllers.BaseApiController;
                UserAuthClient userAuthClient = context.HttpContext.RequestServices.GetService<UserAuthClient>();
                var res = userAuthClient.GetUIDByToken(controller.Token, controller.ProjectType);

                if (res.Data > 0)
                {
                    HttpContextDataHelper.SetUID(context.HttpContext, res.Data);
                }
                else if (IsThrowException)
                {
                    context.Result = new ObjectResult(BaseApiController.MustLogin());
                    //context.Result = new JsonResult(BaseApiController.MustLogin());
                    //不能报错，否则tracing会比 ExceptionProcessAttribute 先捕获到错误，导致接口记录成了报错状态
                    //throw new MustLoginException();
                }
                else if (!IsThrowException)
                {
                    HttpContextDataHelper.SetUID(context.HttpContext, 0);
                }
            }

            await base.OnActionExecutionAsync(context, next);
        }
    }
}
