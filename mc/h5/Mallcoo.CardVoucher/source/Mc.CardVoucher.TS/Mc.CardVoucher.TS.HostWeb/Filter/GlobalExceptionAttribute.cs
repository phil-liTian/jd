using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.TS.HostWeb.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GlobalExceptionAttribute : ExceptionFilterAttribute
    {
        public override async Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception != null)
            {
                Raven.Rpc.Tracing.Helpers.TracingHelper.TraceLogs.Code = "-1";
                Raven.Rpc.Tracing.Helpers.TracingHelper.TraceLogs.IsException = true;

                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("exceptioninfo", context.Exception.ToString());
            }

            await base.OnExceptionAsync(context);
        }
    }
}