using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Mc.Mall.ClientApp.API.HostCore.Exceptions;
using Mc.Mall.ClientApp.API.HostCore.Controllers;

namespace Mc.Mall.ClientApp.API.HostCore.Filters
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class CustomExceptionAttribute : ActionFilterAttribute, IActionFilter
    {
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            if (actionExecutedContext.Exception != null)
            {
                if (actionExecutedContext.Exception is UserTokenErrorException)
                {
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.UserTokenError());
                }
            }
            base.OnActionExecuted(actionExecutedContext);
        }

    }
    
}