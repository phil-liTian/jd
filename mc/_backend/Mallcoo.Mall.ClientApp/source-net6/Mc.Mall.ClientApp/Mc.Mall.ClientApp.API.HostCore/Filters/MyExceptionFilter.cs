using Mc.Mobile.API.Util.Controllers;
using Mc.Mobile.API.Util.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Mall.ClientApp.API.HostCore.Filters
{
    public class MyExceptionFilter : IAsyncExceptionFilter
    {
        public Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception != null && context.Exception is UserTokenErrorException)
            {
                context.Result = new OkObjectResult(BasicApiController.UserTokenError());
                return Task.CompletedTask;
            }

            context.Result = new OkObjectResult(BasicApiController.Error(context.Exception));
            return Task.CompletedTask;
        }
    }
}
