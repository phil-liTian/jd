using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;

namespace Mc.Invite.ClientApp.API.HostWeb.Filter
{
    [AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
    public class QRBonusErrorLogAttribute : ActionFilterAttribute, IActionFilter
    {
        public override async Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            //var response = (actionExecutedContext.Response.Content as System.Net.Http.ObjectContent).Value as Service.ContractModel.XTD.XTDQRCodePointResponse;
            //if (response != null && response.Code != 1)
            //{
            //    await Service.Logs.QRBonusErrorLogService.Log(response);
            //}
            //await base.OnActionExecutedAsync(actionExecutedContext, cancellationToken);
        }
    }
}