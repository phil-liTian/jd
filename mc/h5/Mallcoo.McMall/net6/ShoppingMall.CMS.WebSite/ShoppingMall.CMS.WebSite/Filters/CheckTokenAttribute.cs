using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.WebSite.Core;

namespace ShoppingMall.CMS.WebSite.Filters
{
    /// <summary>
    ///  Token检查过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckLoginAttribute : CheckLoginBaseAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
            : base(WebConfig.LoginUrl, WebConfig.SiteDomain, callbackUrl, true, order)
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            ////注：可能受限于当前的后台权限判断，当 ShopID 是虚拟时，登陆会失败，此处做特殊处理
            var isAjax = filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            //虚拟商户ID 大于等于 7777777
            long.TryParse(System.Web.HttpContext.Current.Request["shopID"] ?? "", out long virtulShopID);
            
            if (isAjax && (virtulShopID == WebConfig.VirtulShopID))
            {
                filterContext.Result = null;
            }
        }
    }
}
