using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Controllers;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Exceptions;
using Mc.MultiMedia.Upload.Exceptions;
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
                if (context.Exception is FormatException || context.Exception is ArgumentException)
                {
                    context.Result = new OkObjectResult(CustomResponse(-1, context.Exception.Message));
                    context.ExceptionHandled = true;
                }
            }
            await base.OnExceptionAsync(context);
        }

        public static ResponseModel CustomResponse(int code, string message)
        {
            ResponseModel result = new ResponseModel();
            result.Code = code;
            result.Message = string.IsNullOrEmpty(message) ? "系统异常" : message;

            return result;
        }
    }
}