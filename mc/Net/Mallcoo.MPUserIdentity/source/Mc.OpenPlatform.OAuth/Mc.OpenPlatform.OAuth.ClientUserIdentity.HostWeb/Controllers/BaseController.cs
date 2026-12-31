using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Controllers
{
    /// <summary>
    /// 父控制器
    /// </summary>
    [OperateLog]
    public class BaseController : Controller
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 参数错误跳转地址
        /// </summary>
        public string ParameterErrorUrl = "~/ParameterError.html?errorMsg=";

        /// <summary>
        /// 轻应用用户Token
        /// </summary>
        public string Token_Lapp { get; set; }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            GetCookieInfo();

            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 获取Lapp登录地址
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="callbackUrl">回调地址</param>
        /// <returns></returns>
        public string GetLappLoginUrl(long mid, string callbackUrl)
        {
            return WebConfig.SiteUrl_Lapp + mid + "/User/InitAuthInfo/?url=" + HttpUtility.UrlEncode(callbackUrl);
        }

        /// <summary>
        /// 获取Lapp登录后重定向URL
        /// </summary>
        /// <param name="appid">应用ID</param>
        /// <param name="callbackUrl">回调地址</param>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        public string GetLappLoginCallbackUrl(string appid, string callbackUrl, long mid)
        {
            return WebConfig.SiteUrl + "Authorize/GetTicket?appid=" + appid + "&callbackUrl=" + HttpUtility.UrlEncode(callbackUrl) + "&mid=" + mid;
        }

        /// <summary>
        /// 获取Cookie信息
        /// </summary>
        private void GetCookieInfo()
        {
            //获取Lapp存储的Cookie
            var _cookie = System.Web.HttpContext.Current.Request.Cookies[WebConfig.AuthorizeLoginCookieName];
            //判断Cookie是否存在
            if (_cookie != null)
            {
                MallID = Convert.ToInt64(_cookie["mid"]);
                Token_Lapp = _cookie["token"];
            }
        }

        /// <summary>
        /// 清除cookie
        /// </summary>
        /// <returns></returns>
        public static void RemoveCookie()
        {
            var _cookie = new HttpCookie(WebConfig.AuthorizeLoginCookieName);
            _cookie.Expires = DateTime.Now.AddDays(-1);
            _cookie.Value = null;
            _cookie.Domain = WebConfig.Domain;
            System.Web.HttpContext.Current.Response.Cookies.Set(_cookie);
        }
    }
}