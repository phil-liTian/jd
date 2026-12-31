using Mc.MPUserIdentity.AuthService.Client.Mvc;
using ShoppingMall.CMS.WebSite.Controllers;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;

namespace ShoppingMall.CMS.WebSite.Filters
{
    /// <summary>
    ///  Token检查过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckLoginAttribute : CheckTokenAttribute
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

            //注：可能受限于当前的后台权限判断，当 ShopID 是虚拟时，登陆会失败，此处做特殊处理
            if(filterContext.HttpContext.Request.IsAjaxRequest() && System.Web.HttpContext.Current.Request["shopID"] == WebConfig.VirtulShopID.ToString())
            {
                filterContext.Result = null;
            }
        }
    }
}
