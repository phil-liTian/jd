
using Mallcoo.AspNetCore.MP;
using Microsoft.AspNetCore.Mvc.Filters;


namespace Mc.Park.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(int order = 10)
            : base(WebConfig.SiteDomain_Login, WebConfig.SiteDomain_Current, WebConfig.SiteDomain_Current, true, order)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            base.OnActionExecuting(filterContext);
        }
        
    }
}