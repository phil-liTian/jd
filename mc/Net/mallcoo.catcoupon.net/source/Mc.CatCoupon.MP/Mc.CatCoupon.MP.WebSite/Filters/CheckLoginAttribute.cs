using Mallcoo.AspNetCore.MP;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CatCoupon.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute: CheckLoginBaseAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(Mc.CatCoupon.MP.WebSite.Core.WebConfig.Site_Passport, Mc.CatCoupon.MP.WebSite.Core.WebConfig.Site_CatCoupon, callbackUrl, true, order)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }
    }
}