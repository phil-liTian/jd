using Mc.AppStore.ClientApp.API.HostCore.Controllers;
using Mc.AppStore.ClientApp.API.HostCore.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Net.Http;
using System.Threading;
using System.Web.Http.Controllers;

namespace Mc.AppStore.ClientApp.API.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : ActionFilterAttribute, IActionFilter
    {
        public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (actionExecutedContext.Exception != null)
            {
                if (actionExecutedContext.Exception is UserTokenErrorException)
                {
                    actionExecutedContext.Exception = null;
                    actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.UserTokenError());
                }  
            }
            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
         

        ///// <summary>
        ///// OnException
        ///// </summary>
        ///// <param name="actionExecutedContext"></param>
        //public override void OnException(HttpActionExecutedContext actionExecutedContext)
        //{
        //    if (actionExecutedContext.Exception != null)
        //    {
        //        if (actionExecutedContext.Exception is UserTokenErrorException)
        //        {
        //            actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.UserTokenError());
        //        }
        //        else
        //        {
        //            actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.Error(actionExecutedContext.Exception));
        //        }
        //    }

        //    base.OnException(actionExecutedContext);
        //}
    }
}
