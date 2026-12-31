using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserToken_NotThrowAttribute : CheckUserTokenAttribute
    {

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            base.IsThrowException = false;
            await base.OnActionExecutionAsync(context, next);
        }
    }
}
