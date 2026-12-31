using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using WuYue.BI.Api.Controllers;

namespace WuYue.BI.Api.Filter
{
    /// <summary>
    /// 检查商场权限
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckMallIDsAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            var controller = actionContext.ControllerContext.Controller as BaseApiController;
            await controller.LoadShowMallIds(); 
            await base.OnActionExecutingAsync(actionContext, cancellationToken);
        }
    }
}