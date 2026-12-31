using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.AuthService.Client.Mvc
{

    /// <summary>
    /// 第三方认证
    /// </summary>
    public class InnerAuth
    {
        /// <summary>
        /// 判断第三方认证
        /// </summary>
        /// <param name="filterContext"></param>
        public static bool Auth(ActionExecutingContext filterContext)
        {
            //请求体
            var request = filterContext.HttpContext.Request;
            //ajax请求不走认证
            if (filterContext.HttpContext.Request.IsAjaxRequest())
                return false;

            //回调地址
            var callbackMP = request.Url.AbsoluteUri.ToString();
            //环境变量
            var envirement = GetEnvireMent(callbackMP);

            #region 根据参数及用户判断是否走联登
            var isInnerAuth = false;
            var iauthId = request.QueryString["_iaid"];
            long userId = 0;
            CMSUserSModel loginUser = null;
            //已登录用户依据用户信息判断联登状态
            if (WebSiteAuth.IsLogin())
            {
                loginUser = WebSiteAuth.GetLoginUser();
                iauthId = loginUser.AuthID;
                userId = loginUser.ID;
                if (string.IsNullOrWhiteSpace(iauthId))
                {
                    if (loginUser.IdentityType == Enum.CMSUserType.MallGroupUser ||
                        loginUser.IdentityType == Enum.CMSUserType.MallUser ||
                        loginUser.IdentityType == Enum.CMSUserType.ShopUser)
                    {
                        var userGroupId = loginUser.GroupIDList == null || loginUser.GroupIDList.Count == 0 ? 0 : loginUser.GroupIDList.First();
                        var userMallId = loginUser.MallIDList == null || loginUser.MallIDList.Count == 0 ? 0 : loginUser.MallIDList.First();
                        iauthId = GetIauthID(envirement, userGroupId, userMallId, (int)loginUser.IdentityType);
                    }
                    if (loginUser.IdentityType == Enum.CMSUserType.GroupMallUser)
                    {
                        iauthId = GetIauthID(envirement, ListToString(loginUser.MallIDList));
                    }
                    isInnerAuth = !string.IsNullOrWhiteSpace(iauthId);
                }
                else
                {
                    isInnerAuth = IsInnerAuth(envirement, iauthId);
                }

            }
            //未登录用户依据联登ID判断联登状态
            else
            {
                isInnerAuth = IsInnerAuth(envirement, iauthId);
            }
            //未开启联登返回正常逻辑  如果是联登用户直接强退
            if (!isInnerAuth)
            {
                if (userId > 0 && !string.IsNullOrWhiteSpace(loginUser.AuthID))
                {
                    var logout = GetLogOutUrl(envirement, callbackMP);
                    filterContext.Result = new RedirectResult(logout);
                    return true;
                }
                ReplaceParam(filterContext);
                return false;
            }
            #endregion

            #region 已登录用户验证Ticket
            if (userId > 0)
            {
                var accout = CheckThirdTicket(envirement, userId, iauthId);
                if (!string.IsNullOrWhiteSpace(accout))
                {
                    ReplaceParam(filterContext);
                    return false;
                }
            }
            #endregion

            #region 跳转认证
            //强转https
            var scheme = request.Url.Scheme;
            if (scheme == "http")
            {
                callbackMP = callbackMP.Replace("http:", "https:");
            }
            //过滤url里的端口号
            var port = request.Url.Port;
            if (port > 80)
            {
                callbackMP = callbackMP.Replace(":" + port.ToString(), "");
            }
            var innerAuthUrl = GetInnerAuthUrl(envirement, iauthId, callbackMP);
            filterContext.Result = new RedirectResult(innerAuthUrl);
            return true;
            #endregion

        }

        /// <summary>
        /// 获取环境变量
        /// </summary>
        /// <returns></returns>
        private static string GetEnvireMent(string url)
        {
            string envirement = "";
            if (url.IndexOf("-t.mallcoo") > 0)
            {
                envirement = "-t";
            }
            if (url.IndexOf("-p.mallcoo") > 0)
            {
                envirement = "-p";
            }
            return envirement;
        }

        /// <summary>
        /// 验证是否开启配置
        /// </summary>
        /// <returns></returns>
        private static bool IsInnerAuth(string envirement, string iauthId)
        {
            var isInnerAuth = false;
            if (string.IsNullOrWhiteSpace(iauthId))
            {
                return isInnerAuth;
            }
            var servieUrl = string.Format("https://m{0}.mallcoo.cn/api/iauth", envirement);
            var getUrl = string.Format("{0}/Project/v1/Config/IsInnerAuth?iauthId={1}", servieUrl, iauthId);
            using (var webClient = new WebClient())
            {
                var result = Encoding.UTF8.GetString(webClient.DownloadData(getUrl));
                bool.TryParse(result, out isInnerAuth);
            }
            return isInnerAuth;
        }
        /// <summary>
        /// 验证是否开启配置,并返回配置的联登ID
        /// </summary>
        /// <returns></returns>
        private static string GetIauthID(string envirement, long groupId, long mallId, int userType)
        {
            var iauthId = string.Empty; ;
            var servieUrl = string.Format("https://m{0}.mallcoo.cn/api/iauth", envirement);
            var getUrl = string.Format("{0}/Project/v1/Config/GetIauthID?groupID={1}&mallId={2}&&userType={3}", servieUrl, groupId, mallId, userType);
            using (var webClient = new WebClient())
            {
                iauthId = Encoding.UTF8.GetString(webClient.DownloadData(getUrl));
            }
            return iauthId;
        }
        /// <summary>
        /// 验证是否开启配置,并返回配置的联登ID【多商场专用】
        /// </summary>
        /// <returns></returns>
        private static string GetIauthID(string envirement, string mallId)
        {
            var iauthId = string.Empty; ;
            var servieUrl = string.Format("https://m{0}.mallcoo.cn/api/iauth", envirement);
            var getUrl = string.Format("{0}/Project/v1/Config/GetIauthID2?&mallId={1}", servieUrl, mallId);
            using (var webClient = new WebClient())
            {
                iauthId = Encoding.UTF8.GetString(webClient.DownloadData(getUrl));
            }
            return iauthId;
        }

        /// <summary>
        /// 验签并取回用户第三方账号
        /// </summary>
        /// <returns></returns>
        private static string CheckThirdTicket(string envirement, long cmsUserId, string iauthId)
        {
            using (var webClient = new WebClient())
            {
                var servieUrl = string.Format("https://m{0}.mallcoo.cn/api/iauth/", envirement);
                var getUrl = string.Format("{0}/Project/v1/Config/CheckThirdTicket?cmsUserID={1}&iauthId={2}", servieUrl, cmsUserId, iauthId);
                return Encoding.UTF8.GetString(webClient.DownloadData(getUrl));
            }
        }

        /// <summary>
        /// 认证地址
        /// </summary>
        /// <returns></returns>
        private static string GetInnerAuthUrl(string envirement, string iauthId, string callBackMP)
        {
            return string.Format("https://iauth.mp{0}.mallcoo.cn/Auth/Check?_iaid={1}&callbackMP={2}", envirement, iauthId, HttpUtility.UrlEncode(callBackMP));
        }
        /// <summary>
        /// 退出地址
        /// </summary>
        /// <returns></returns>
        private static string GetLogOutUrl(string envirement, string callBackMP)
        {
            return string.Format("https://passport.mp{0}.mallcoo.cn/home/loginout?callbackUrl={1}", envirement, HttpUtility.UrlEncode(callBackMP));
        }
        /// <summary>
        /// 记录本地日志
        /// </summary>
        /// <param name="messgae"></param>
        private static void LogTxt(string messgae)
        {
            try
            {
                var IsInnerAuthLog = ConfigurationManager.AppSettings["IsInnerAuthLog"];
                if (!string.IsNullOrWhiteSpace(IsInnerAuthLog) && IsInnerAuthLog.ToLower() == "true")
                {
                    var path = System.AppDomain.CurrentDomain.BaseDirectory + "log" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    System.IO.File.AppendAllText(path, "\r\n" + DateTime.Now.ToString("HH:mm:ss.fff") + " - " + messgae);
                }
            }
            catch { }
        }
        /// <summary>
        /// 删掉联登参数
        /// </summary>
        /// <param name="filterContext"></param>
        private static void ReplaceParam(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var url = request.Url.AbsoluteUri;
            //过滤url里的端口号
            var port = request.Url.Port;
            if (port > 80)
            {
                url = url.Replace(":" + port.ToString(), "");
            }
            var index = url.IndexOf("_iaid=");
            if (index > 0)
            {
                url = url.Remove(index - 1);
                filterContext.Result = new RedirectResult(url);
            }

        }
        private static string ListToString(List<long> list, string s = ",")
        {

            var str = string.Empty;
            if (list == null || list.Count == 0)
            {
                return str;
            }
            for (int i = 0; i < list.Count; i++)
            {
                str += list[i];
                if (i < list.Count - 1)
                {
                    str += s;
                }
            }
            return str;
        }
    }
}