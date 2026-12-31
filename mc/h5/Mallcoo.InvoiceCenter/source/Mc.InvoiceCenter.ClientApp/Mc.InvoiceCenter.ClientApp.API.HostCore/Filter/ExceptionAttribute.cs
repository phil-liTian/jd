using Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers;
using Mc.InvoiceCenter.ClientApp.API.HostCore.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class ExceptionAttribute : ActionFilterAttribute, IActionFilter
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
    }
}
