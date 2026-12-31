using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.ClientUser.WebAPP.Filters
{
    /// <summary>
    /// 已登录的用户无需再登录，直接跳至center页面
    /// </summary>
    public class SkipLoginAttribute : ActionFilterAttribute
    {
        public SkipLoginAttribute() : base()
        {
            Order = 12;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var curDomain = SiteCommon.GetCurrentDomain(request);

            string token = HttpContextData.Token;
            if (!string.IsNullOrWhiteSpace(token))
            {
                filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/center");
                return;
            }
        }
    }
}