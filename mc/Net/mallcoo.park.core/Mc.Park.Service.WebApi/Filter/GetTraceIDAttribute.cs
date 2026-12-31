using Microsoft.AspNetCore.Mvc.Filters;
using Nest;
using Raven.Rpc.IContractModel;


namespace Mc.Park.Service.WebApi.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GetTraceIDAttribute : ActionFilterAttribute, IActionFilter
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext actionContext, ActionExecutionDelegate cancellationToken)
        {
            try
            {
                if (actionContext.Controller is Controllers.BaseApiController)
                {
                    var controller = actionContext.Controller as Controllers.BaseApiController;

                    string tracingid = "";
                    RequestModel reqModel = null;
                    foreach (var dic in actionContext.ActionArguments)
                    {
                        reqModel = dic.Value as RequestModel;
                        if (reqModel != null)
                        {
                            tracingid = reqModel.Header?.TraceID;
                            break;
                        }
                    }

                    if (!string.IsNullOrEmpty(tracingid))
                    {
                        actionContext.HttpContext.Items.Add("TraceID", tracingid);
                    }
                }
            }
            catch {}
            await base.OnActionExecutionAsync(actionContext, cancellationToken);
        }
    }
}

