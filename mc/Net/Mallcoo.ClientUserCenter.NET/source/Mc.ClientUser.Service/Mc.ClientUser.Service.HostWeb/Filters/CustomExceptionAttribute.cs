using Mc.ClientUser.Service.HostWeb.Controllers;
using Mc.ClientUser.Service.HostWeb.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.ClientUser.Service.HostWeb.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class CustomExceptionAttribute : ExceptionFilterAttribute
    {
        public override async Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception != null)
            {
                if (context.Exception is UserTokenErrorException)
                {
                    context.Result = new OkObjectResult(BaseApiController.UserTokenError());
                }
                else if (context.Exception is BlowMallError)
                {
                    context.Result = new OkObjectResult(BaseApiController.BlowMallError());
                }
            }
            await base.OnExceptionAsync(context);
        }
    }

}