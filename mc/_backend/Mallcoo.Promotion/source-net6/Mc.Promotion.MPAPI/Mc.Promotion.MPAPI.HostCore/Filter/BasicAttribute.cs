using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Promotion.MPAPI.HostCore.Filter
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        public BasicAttribute()
        {
            Order = 11;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterContext"></param>
        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            await base.OnActionExecutionAsync(filterContext, next);
        }
    }
}
