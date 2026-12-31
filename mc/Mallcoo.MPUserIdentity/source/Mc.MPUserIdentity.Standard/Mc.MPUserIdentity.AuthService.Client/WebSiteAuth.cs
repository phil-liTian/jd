using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Http;

namespace Mc.MPUserIdentity.AuthService.Client
{
    /// <summary>
    /// 后台用户认证
    /// </summary>
    public static class WebSiteAuth
    {
        #region HttpContext Current

        private static IHttpContextAccessor _accessor;
        public static Microsoft.AspNetCore.Http.HttpContext Current => _accessor.HttpContext;

        internal static void Configure(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }
        #endregion

        /// <summary>
        /// SessionCookieName
        /// </summary>
        public const string SessionCookieName = "mp_session";


        /// <summary>
        /// SessionSignKey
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
        /// 判断用户对当前业务是否受数据控制
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        public static bool IsDataControl(int businessId)
        {
            //没有登录返回false
            if (!IsLogin())
                return false;
            var cmsUser = GetLoginUser();
            //取不到登录用户返回false
            if (cmsUser == null)
                return false;
            return AuthAPIClient.GetInstance.IsDataControl(cmsUser.ID, businessId);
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
                    UserSession session = GetSessionInCookie(Current.Request.Cookies);
                    token = session?.Token;
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        //兼容form验证方式
                        token = Current.User.Identity.Name;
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
        /// 从cookie读取会话
        /// </summary>
        /// <param name="cookies"></param>
        /// <returns></returns>
        public static UserSession GetSessionInCookie(IRequestCookieCollection cookies)
        {
            string signedSessionString =string.Empty;

            var hasCookie = cookies.TryGetValue(SessionCookieName,out signedSessionString);
            if (!hasCookie)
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
