using Mc.MPUserIdentity.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;

namespace Mc.MPUserIdentity.Portal.HostWeb.Util
{
    public class CommonBLL
    {
        public static readonly string SystemID = "MPUserIdentity.Portal";
        public static readonly string SystemName = "MP登录系统";
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }

        public static readonly string SiteDomain_MP = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_MP"];
        public static readonly string SiteDomain_CMSAuthService = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];
        public static readonly string AuthDomain = System.Configuration.ConfigurationManager.AppSettings["AuthDomain"];
        public static readonly string Service_User = System.Configuration.ConfigurationManager.AppSettings["Service_User"];

        public static readonly string Site_DoMain = System.Configuration.ConfigurationManager.AppSettings["Site_DoMain"];
        public static readonly string Site_i1 = System.Configuration.ConfigurationManager.AppSettings["Site_i1"];
        public static readonly string Site_Upload = System.Configuration.ConfigurationManager.AppSettings["Site_Upload"];
        public static readonly string Service_Mall = System.Configuration.ConfigurationManager.AppSettings["Service_Mall"];
        /// <summary>
        /// 登录验证手机的用户类型
        /// </summary>
        public static readonly string LoginCheckPhoneUserType = System.Configuration.ConfigurationManager.AppSettings["LoginCheckPhoneUserType"];
        /// <summary>
        /// 登录验证手机的商场（单商场用户）
        /// </summary>
        public static readonly string LoginCheckPhoneMall = System.Configuration.ConfigurationManager.AppSettings["LoginCheckPhoneMall"];
        /// <summary>
        /// 登录验证手机内部用户默认挂靠商场
        /// </summary>
        public static readonly string DefaultMallId = System.Configuration.ConfigurationManager.AppSettings["DefaultMallId"];

        public static readonly string LoginParmCookieName = "login_parm";
        public static readonly string DesKey = "1q2w#E$R";

        public static readonly string IsLogRequest = System.Configuration.ConfigurationManager.AppSettings["IsLogRequest"];

        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        public static readonly string InnerAuthMP = System.Configuration.ConfigurationManager.AppSettings[nameof(InnerAuthMP)];
        public static readonly string InnerAuthAPI = System.Configuration.ConfigurationManager.AppSettings[nameof(InnerAuthAPI)];

        #region md5加密（8, 16）
        /// <summary>
        /// md5加密（8, 16）
        /// </summary>
        /// <param name="s">需要加密的字符串</param>
        /// <returns></returns>
        public static string StrToMd5(string s)
        {
            return Mc.MPUserIdentity.Helper.Common.PasswordEncryption(s);
        }
        #endregion

        #region 获取IP地址

        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetIP()
        {
            try
            {
                string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.UserHostAddress; }
                if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

                return ip;
            }
            catch
            {
                return "";
            }

        }

        /// <summary>
        /// 获取IP地址
        /// </summary>
        /// <returns></returns>
        public static string GetRealIP()
        {
            try
            {

                //string ip = HttpContext.Current.Request.ServerVariables["HTTP_REMOTEIP"];
                //20200406  调整成下面这个参数  上面的参数在请求信息里不存在了
                string ip = HttpContext.Current.Request.ServerVariables["REMOTE-HOST"];
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = HttpContext.Current.Request.UserHostAddress; }
                if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

                LogRequest();

                return ip;
            }
            catch
            {
                return "";
            }

        }


        /// <summary>
        /// 获取IP地址
        /// 取【ALL_RAW】里的参数
        /// 20200.4.7
        /// </summary>
        /// <returns></returns>
        public static string GetRealIPV2()
        {
            try
            {
                var realIp = string.Empty;
                var realIpKey = "X-Forwarded-For";
                var allRaw = HttpContext.Current.Request.ServerVariables["ALL_RAW"];
                if (!string.IsNullOrWhiteSpace(allRaw))
                {
                    var allRawValues = allRaw.Split('\r', '\n');
                    foreach (var value in allRawValues)
                    {
                        if (!string.IsNullOrWhiteSpace(value) && value.Contains(realIpKey))
                        {
                            realIp = value.Split(':')[1];
                            break;
                        }
                    }
                }
                if (string.IsNullOrEmpty(realIp) || realIp == "unknown") { realIp = HttpContext.Current.Request.UserHostAddress; }
                if (realIp.Contains(",")) { realIp = realIp.Split(',')[0]; }

                LogRequest();

                return realIp;
            }
            catch
            {
                return string.Empty;
            }

        }

        /// <summary>
        /// 记录登录信息到本地日志
        /// </summary>
        public static void LogRequest()
        {
            try
            {
                if (IsLogRequest.ToUpper() == "TRUE")
                {
                    var path = System.AppDomain.CurrentDomain.BaseDirectory + "log" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    var keys = HttpContext.Current.Request.ServerVariables.AllKeys;
                    var values = new string[keys.Length];
                    for (int i = 0; i < keys.Length; i++)
                    {
                        File.AppendAllText(path, "\r\n" + "****************************************" + "\r\n" + keys[i] + "=》" + HttpContext.Current.Request.ServerVariables[keys[i]]);
                    }
                    //File.AppendAllText(path, "\r\n" + string.Join(",", values));
                }
            }
            catch
            {

            }

        }
        #endregion 

        #region 添加参数
        /// <summary>
        /// URL添加参数
        /// </summary>
        /// <param name="originUrl"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string AddUrlParams(string originUrl, IDictionary<string, string> data)
        {
            var url = string.Empty;
            var paramsStr = string.Empty;

            var temp = originUrl.Split('?');
            url = temp[0] + "?";
            if (temp.Length > 1)
            {
                paramsStr = temp[1];
            }

            var _data = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(paramsStr))
            {
                temp = paramsStr.Split('&');
                for (var i = 0; i < temp.Length; i++)
                {
                    var _temp = temp[i].Split('=');
                    if (_temp.Length == 2)
                    {
                        _data[_temp[0]] = _temp[1];
                    }
                }
            }

            foreach (var d in data)
            {
                _data[d.Key] = d.Value;
            }

            foreach (var d in _data)
            {
                url += string.Format("{0}={1}&", d.Key, d.Value);
            }
            return url.Substring(0, url.Length - 1);
        }

        #endregion
        /// <summary>
        /// 将会话写入cookie
        /// </summary>
        /// <param name="context"></param>
        /// <param name="session"></param>
        /// <param name="isPersistent"></param>
        public static void SaveSessionToCookie(HttpContextBase context, UserSession session, bool isPersistent, uint persistentDays)
        {
            string sessionString = session.Encrypt();
            string sign = StrToMd5(sessionString + Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionSignKey);
            string signedSessionString = sessionString + sign;

            DateTime now = DateTime.Now;
            DateTime expire;
            if (isPersistent)
            {
                expire = now.AddDays(persistentDays);
            }
            else
                expire = DateTime.MinValue;

            var cookie = context.Response.Cookies[Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName];
            if (cookie == null)
            {
                cookie = new HttpCookie(Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName);
            }

            cookie.Value = signedSessionString;
            cookie.Expires = expire;
            cookie.Domain = AuthDomain;
            //cookie.HttpOnly = true;//注释原因：前后台分离，前端需要操作Cookie
            context.Response.Cookies.Set(cookie);
        }
        /// <summary>
        /// 从cookie读取会话
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static UserSession GetSessionInCookie(HttpContextBase context)
        {
            return Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetSessionInCookie(context.Request.Cookies);
        }
        /// <summary>
        /// 删除cookie中的会话
        /// </summary>
        /// <param name="context"></param>
        public static void RemoveSessionInCookie(HttpContextBase context)
        {

            var cookie = context.Response.Cookies[Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName];
            if (cookie != null)
            {
                cookie.Expires = DateTime.Now.AddDays(-100);
                cookie.Domain = AuthDomain;
                context.Response.Cookies.Set(cookie);
            }
            //context.Response.Cookies.Add(new HttpCookie(Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName, null)
            //{
            //    Domain = AuthDomain,
            //    Expires = DateTime.MinValue
            //});
        }

        /// <summary>
        /// 跳转到自定义500错误页
        /// </summary>
        /// <param name="msg"></param>
        public static void Goto500Error(string msg = "")
        {
            HttpContext.Current.Response.Redirect("/error.html");
            HttpContext.Current.Response.End();
        }
        /// <summary>
        /// 判断是否合法url
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static bool IsLegalUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return true;
            }
            if (url.ToLower().Contains("javascript"))
            {
                return false;
            }
            if (url.ToLower().Contains("console.log"))
            {
                return false;
            }
            if (url.ToLower().Contains("mallcoo"))
            {
                return true;
            }
            url = WebUtility.HtmlDecode(url);
            string pattern = @"^(ht|f)tp(s?)\:\/\/[0-9a-zA-Z]([-.\w]*[0-9a-zA-Z])*(:(0-9)*)*(\/?)([a-zA-Z0-9\-\.\?\,\'\/\\\+&%\$#_]*)?$";
            var isUrl = Regex.IsMatch(url, pattern);
            return isUrl;
        }

    }
}