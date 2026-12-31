using Mc.Face.Service.HostWeb.Controllers;
using Mc.Face.Service.HostWeb.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Face.Service.HostWeb.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class CustomExceptionAttribute : ExceptionFilterAttribute
    {
        public override Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception != null)
            {
                if (context.Exception is UserTokenErrorException)
                {
                    context.Result = new OkObjectResult(BaseApiController.UserTokenError());
                }
            }
            return base.OnExceptionAsync(context);
        }
    }

}