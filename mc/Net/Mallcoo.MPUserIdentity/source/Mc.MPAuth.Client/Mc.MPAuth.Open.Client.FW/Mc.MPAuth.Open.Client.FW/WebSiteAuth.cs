using Mc.MPAuth.Open.Client.FW;
using Mc.MPAuth.Open.ContractModel;
using System;
using System.Web;

namespace Mc.MPAuth.Open.Client.FW
{
    /// <summary>
    /// 
    /// </summary>
    public static class WebSiteAuth
    {
        /// <summary>
        /// 
        /// </summary>
        public const string SessionCookieName = "mp_session";
        /// <summary>
        /// 
        /// </summary>
        public const string SessionSignKey = "&(H&%^$Fyghg55DVG";

        /// <summary>
        /// 是否登录状态
        /// </summary>
        /// <returns></returns>
        public static bool IsLogin()
        {
            var token = GetToken();
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }
            else
            {
                return AuthAPIClient.GetInstance.CheckUserToken(token);
            }
        }


        /// <summary>
        /// 获取登录用户
        /// </summary>
        /// <returns></returns>
        public static CMSUserSModel GetLoginUser()
        {
            var cmsUser = HttpContextData.CMSUser;
            if (cmsUser == null)
            {
                var token = GetToken();
                if (!string.IsNullOrWhiteSpace(token))
                {
                    cmsUser = AuthAPIClient.GetInstance.GetUserByToken(token);
                    HttpContextData.CMSUser = cmsUser;
                }
            }
            return cmsUser;
        }


        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <returns></returns>
        public static string GetToken()
        {
            try
            {
                var token = HttpContextData.Token;
                if (string.IsNullOrWhiteSpace(token))
                {
                    UserSession session = GetSessionInCookie(System.Web.HttpContext.Current.Request.Cookies);
                    token = session?.Token;
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        token = System.Web.HttpContext.Current.User.Identity.Name;
                    }
                    HttpContextData.Token = token;
                }
                return token;
            }
            catch(Exception ex)
            {
                return string.Empty;
            }
        }


        /// <summary>
        /// 从cookie读取会话
        /// </summary>
        /// <param name="cookies"></param>
        /// <returns></returns>
        internal static UserSession GetSessionInCookie(HttpCookieCollection cookies)
        {
            HttpCookie cookie = cookies.Get(SessionCookieName);
            if (cookie == null)
                return null;
            int signLength = Common.PasswordLength;
            string signedSessionString = cookie.Value;
            if (string.IsNullOrWhiteSpace(signedSessionString))
            {
                return null;
            }
            string sessionString = signedSessionString.Substring(0, signedSessionString.Length - signLength);
            string expectSign = signedSessionString.Substring(signedSessionString.Length - signLength);
            string actualSign = Common.PasswordEncryption(sessionString + SessionSignKey);
            if (expectSign != actualSign)
                return null;
            return new UserSession(sessionString);
        }

        /// <summary>
        /// 设置默认参数
        /// </summary>
        public static void SetDefaultParams()
        {
            HttpContextData.Token = GetToken();
        }
    }
}
