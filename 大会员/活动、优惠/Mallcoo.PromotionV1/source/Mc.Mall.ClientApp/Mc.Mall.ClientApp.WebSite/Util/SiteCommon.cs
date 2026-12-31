using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite
{
    public static class SiteCommon
    {
        /// <summary>
        /// Cookie中存储的_token名
        /// </summary>
        public const string Cookie_TokenName = "_token";
        /// <summary>
        /// Cookie中存储的uid
        /// </summary>
        public const string Cookie_UID = "_uid";
        /// <summary>
        /// Cookie中存储的 基础信息（包括 mid）
        /// </summary>
        //public const string Cookie_Basics = "_app_info";
        /// <summary>
        /// Cookie中存储的_openId
        /// </summary>
        public const string Cookie_OpenID = "_openId";

        /// <summary>
        /// Cookie中存储的_mid
        /// </summary>
        public const string Cookie_MID = "_mid";

        #region cookie
        #region 写入cookie
        /// <summary>
        /// 写入cookie
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="domain"></param>
        public static void SetCookie(string key, string value, string domain = null)
        {
            var cookie = HttpContext.Current.Response.Cookies[key].HasKeys ? HttpContext.Current.Response.Cookies[key] : HttpContext.Current.Request.Cookies[key];
            if (domain != null)
            {
                cookie.Domain = domain;
            }
            cookie.Value = HttpUtility.UrlEncode(value);
            cookie.Expires = DateTime.Now.AddDays(WebConfig.CookieExpiresDays);
            HttpContext.Current.Response.Cookies.Set(cookie);
        }
        #endregion

        #region 获取cookie
        /// <summary>
        /// 获取cookie
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetCookie(string key)
        {
            if (HttpContext.Current.Response.Cookies.AllKeys.Contains(key))
            {
                var cookie = HttpContext.Current.Response.Cookies.Get(key);
                var revalue = HttpUtility.UrlDecode(cookie.Value);
                cookie.Domain = WebConfig.CookieCommonDomain;
                return revalue;
            }
            else
            {
                var cookie = HttpContext.Current.Request.Cookies[key];
                if (cookie != null)
                {
                    cookie.Domain = WebConfig.CookieCommonDomain;
                    return HttpUtility.UrlDecode(cookie.Value);
                }
                else
                {
                    return null;
                }
            }
        }
        #endregion

        #region 清除cookie
        /// <summary>
        /// 清除所有cookie
        /// </summary>
        public static void ClearCookieAll()
        {

            foreach (var key in HttpContext.Current.Request.Cookies.AllKeys)
            {
                var cookie = HttpContext.Current.Request.Cookies[key];
                cookie.Domain = WebConfig.CookieCommonDomain;
                cookie.Expires = DateTime.Now.AddDays(-100);
                HttpContext.Current.Response.Cookies.Set(cookie);
            }
        }

        /// <summary>
        /// 清除cookie
        /// </summary>
        /// <param name="key"></param>
        /// <param name="domain"></param>
        public static void ClearCookie(string key, string domain)
        {
            var cookie = HttpContext.Current.Request.Cookies[key];

            if (cookie != null)
            {
                cookie.Domain = domain;
                cookie.Expires = DateTime.Now.AddDays(-100);
                HttpContext.Current.Response.Cookies.Set(cookie);
            }
        }
        #endregion

        #endregion


        #region 获取绝对地址
        /// <summary>
        /// 获取绝对地址
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string AbsoluteUrl(string url)
        {
            if (!string.IsNullOrEmpty(WebConfig.RootUrl))
            {
                if (url.Length > 0 && url[0] == '~')
                {
                    return string.Concat('~', WebConfig.RootUrl, url.Substring(1));
                }
                else
                {
                    return string.Concat(WebConfig.RootUrl, url);
                }
            }
            else
                return url;
        }

        /// <summary>
        /// 获取绝对地址
        /// </summary>
        /// <param name="urlHelper"></param>
        /// <param name="actionName"></param>
        /// <param name="controllerName"></param>
        /// <returns></returns>
        public static string AbsoluteAction(UrlHelper urlHelper, string actionName, string controllerName)
        {
            var url = urlHelper.Action(actionName, controllerName);
            if (!string.IsNullOrEmpty(WebConfig.RootUrl))
            {
                return string.Concat(WebConfig.RootUrl, url);
            }
            else
                return url;
        }
        #endregion

        #region 判断请求是否来自微信客户端

        public static bool IsFromWeiXin(this HttpRequestBase request)
        {
            return !string.IsNullOrEmpty(request.UserAgent) && request.UserAgent.ToLower().Contains("micromessenger");
        }

        public static bool IsFromWeiXin(this HttpRequest request)
        {
            return !string.IsNullOrEmpty(request.UserAgent) && request.UserAgent.ToLower().Contains("micromessenger");
        }

        #endregion

        #region 获取基础信息
        /// <summary>
        /// 获取MallID
        /// </summary>
        /// <returns></returns>
        public static long GetMallID()
        {
            return HttpContextData.MallID;
        }

        #endregion
    }
}