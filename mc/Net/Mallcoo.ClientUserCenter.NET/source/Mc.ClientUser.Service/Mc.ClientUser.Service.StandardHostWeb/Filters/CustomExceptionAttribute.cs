using Mc.ClientUser.Service.HostCore.Controllers;
using Mc.ClientUser.Service.HostCore.Exceptions;
using Mc.ClientUser.Service.StandardHostWeb.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.ClientUser.Service.StandardHostWeb.Filters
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