using Mc.Mobile.API.Util.Controllers;
using Mc.Mobile.API.Util.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Custom.ClientApp.Service.Ext
{
     [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ExceptionFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Exception != null)
            {
                var result = new Mobile.API.Util.Models.ResponseModel();
                var ex = context.Exception;
                switch (ex)
                {
                    case UserTokenErrorException:
                        result = BasicApiController.UserTokenError();
                        break;
                    default:
                        result = BasicApiController.Error(ex);
                        break;
                }
                context.Exception = null;
                context.ExceptionHandled = true;
                context.Result = new OkObjectResult(result);
            }
            base.OnActionExecuted(context);
        }
    }
}
