using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace Mc.MPUserIdentity.AuthService.Client
{
    /// <summary>
    /// 通过头文件判断用户登陆状态
    /// </summary>
    public static class WebSiteAuthByHeader
    {
        /// <summary>
        /// 
        /// </summary>
        public const string SessionHeaderName = "mp-session";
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
            return !string.IsNullOrWhiteSpace(GetToken());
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
                    cmsUser = AuthAPIClient.GetInstance.GetCMSUser(token);
                    HttpContextData.CMSUser = cmsUser;
                }
            }

            return cmsUser;
        }

        #region 判断当前用户是否首次登录系统
        /// <summary>
        /// 判断当前用户是否首次登录系统
        /// </summary>
        /// <returns></returns>
        public static bool IsFirstLogin()
        {
            var user = GetLoginUser();
            if (user != null && user.IsActivation != 1)
            {
                return false;
            }
            else
                return true;
        }

        #endregion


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
                    UserSession session = GetSessionInHeader(System.Web.HttpContext.Current.Request.Headers);
                    token = session?.Token;
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        //兼容form验证方式
                        token = System.Web.HttpContext.Current.User.Identity.Name;
                    }
                    HttpContextData.Token = token;
                }
                return token;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 从header读取session_mp
        /// </summary>
        /// <param name="headers"></param>
        /// <returns></returns>
        public static UserSession GetSessionInHeader(NameValueCollection headers)
        {
            string signedSessionString = headers.Get(SessionHeaderName);
            if (string.IsNullOrEmpty(signedSessionString))
                return null;
            int signLength = Common.PasswordLength;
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
