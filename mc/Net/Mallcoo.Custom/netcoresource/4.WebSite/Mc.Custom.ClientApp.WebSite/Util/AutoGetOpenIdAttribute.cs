using Mallcoo.Extensions;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using Mallcoo.AspNetCore.Mvc.Extensions;
using System.Drawing;

namespace Mc.Custom.ClientApp.WebSite.Util
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class AutoGetOpenIdAttribute : ActionFilterAttribute
    {
        private readonly bool _isHardValidOpenIdForAlipay;
        // 是否需要用户登录
        public bool IsNeedToken { get; set; }

        public AutoGetOpenIdAttribute(int order = 10,bool needToken = false)
        {
            base.Order = order;
            _isHardValidOpenIdForAlipay = true;
            IsNeedToken = needToken;
        }

        public AutoGetOpenIdAttribute(bool isHardValidOpenIdForAlipay, int order = 10, bool needToken = false)
        {
            base.Order = order;
            _isHardValidOpenIdForAlipay = isHardValidOpenIdForAlipay;
            IsNeedToken = needToken;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HasMarkerAttribute<IgnoreAutoGetOpenIdAttribute>() || filterContext?.HttpContext == null)
            {
                return;
            }

            HttpRequestBase request = filterContext.HttpContext.Request;
            string cookie = filterContext.HttpContext.GetCookie("_wx_authid");
            string token = SiteCommon.GetCookie("_token");
            long mallID = HttpContextData.MallID;
            
            if (cookie.IsTruthy() && (!IsNeedToken || string.IsNullOrEmpty(token)))
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            string text = string.Empty;
            if (filterContext.HttpContext.Request.IsFromAli())
            {
                if (!_isHardValidOpenIdForAlipay && HasAgoId(request))
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }

                text = GetAlipayOpenIdUrl(request,mallID);
            }
            else if (filterContext.HttpContext.Request.IsFromWeiXin())
            {
                text = SiteCommon.GetAcceptWeiXinOpenIDUrl(mallID);
            }

            if (text.IsTruthy())
            {
                filterContext.Result = new RedirectResult(text);
            }

            base.OnActionExecuting(filterContext);
        }

        public static bool HasAgoId(HttpRequestBase request)
        {
            return (HttpUtility.ParseQueryString(request.Url.Query)?.Get("_mcagoid")?.IsTruthy()).GetValueOrDefault();
        }

        public static string GetAlipayOpenIdUrl(HttpRequestBase me, long mallId)
        {
            return string.Format(BasicWebConfig.SiteDomain_Passport + mallId + "/ALi/AutoGetOpenID?redirectUrl=" + HttpUtility.UrlEncode(me.GetAbsoluteUri()));
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class IgnoreAutoGetOpenIdAttribute : ActionFilterAttribute
    {
    }
}
