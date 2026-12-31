using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ShoppingMall.Web.Util
{
    public static class HttpCookieHelper
    {
        /// <summary>
        /// 存入Cookie
        /// </summary>
        /// <param name="cookieName">cookie名</param>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="expires">过期时间</param>
        /// <param name="domain"></param>
        public static void SetCookie(string cookieName, string key, string value, DateTime expires, string domain = null)
        {
            HttpCookie cookie = new HttpCookie(cookieName);
            cookie.Values.Add(key, value);
            HttpContext.Current.Response.AppendCookie(cookie);
            cookie.Expires = expires;
            if (string.IsNullOrEmpty(domain))
                cookie.Domain = domain;

            //cookie跨域
            //HttpContext.Current.Response.Headers.Add("P3P: CP", "CURa ADMa DEVa PSAo PSDo OUR BUS UNI PUR INT DEM STA PRE COM NAV OTC NOI DSP COR");
            HttpContext.Current.Response.AppendCookie(cookie);
        }

        /// <summary>
        /// 存入Cookie
        /// </summary>
        /// <param name="cookieName">cookie名</param>
        /// <param name="key">键</param>
        /// <param name="value">值</param>
        /// <param name="expires">过期时间</param>
        /// <param name="domain"></param>
        public static void SetCookie(string cookieName, string value, DateTime expires, string domain = null)
        {
            HttpCookie cookie = new HttpCookie(cookieName);
            cookie.Value = value;
            HttpContext.Current.Response.AppendCookie(cookie);
            cookie.Expires = expires;
            if (string.IsNullOrEmpty(domain))
                cookie.Domain = domain;

            //cookie跨域
            //HttpContext.Current.Response.Headers.Add("P3P: CP", "CURa ADMa DEVa PSAo PSDo OUR BUS UNI PUR INT DEM STA PRE COM NAV OTC NOI DSP COR");
            HttpContext.Current.Response.AppendCookie(cookie);
        }

        /// <summary>
        /// 获取到Cookie
        /// </summary>
        /// <param name="cookieName">cookie名</param>
        /// <param name="key">键</param>
        /// <returns></returns>
        public static string GetCookie(string cookieName, string key = null)
        {
            string value = string.Empty;
            if (HttpContext.Current.Request.Cookies[cookieName] == null)
            {
                return value;
            }
            if (!string.IsNullOrEmpty(key))
            {
                value = HttpContext.Current.Request.Cookies[cookieName].Values[key];
            }
            else
            {
                value = HttpContext.Current.Request.Cookies[cookieName].Value;
            }

            return value;
        }

    }
}
