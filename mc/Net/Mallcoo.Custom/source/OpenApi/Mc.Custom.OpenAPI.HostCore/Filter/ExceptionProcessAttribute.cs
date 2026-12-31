using Mc.Custom.OpenAPI.HostCore.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace Mc.Custom.OpenAPI.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionProcessAttribute : ActionFilterAttribute, IActionFilter
    {
        public override Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            if (actionExecutedContext.Exception != null)
            {
                actionExecutedContext.Exception = null;
                actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(BaseApiController.Exception(actionExecutedContext.Exception));
            }
            return base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}
