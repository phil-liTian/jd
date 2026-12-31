using System.Web;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Filters
{
    /// <summary>
    /// 支持跨域访问
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CrossDomainAttribute : ActionFilterAttribute, IActionFilter
    {
        /// <summary>
        /// 支持跨域
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            var context = new HttpContextWrapper(System.Web.HttpContext.Current);

            WebConfig.CrossDomain(context.Request, context.Response);

            base.OnActionExecuting(actionContext);
        }
    }
}
