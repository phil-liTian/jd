using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;

namespace Mc.MPUserIdentity.AuthService.Client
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
                    UserSession session = GetSessionInCookie(System.Web.HttpContext.Current.Request.Cookies);
                    token = session?.Token;
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        //兼容form验证方式
                        token = System.Web.HttpContext.Current.User.Identity.Name;
                    }
                    HttpContextData.Token = token;
                    //token = System.Web.HttpContext.Current.User.Identity.Name;
                    //HttpContextData.Token = token;
                }
                return token;
            }
            catch
            {
                return string.Empty;
            }
        }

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
        /// 从cookie读取会话
        /// </summary>
        /// <param name="cookies"></param>
        /// <returns></returns>
        public static UserSession GetSessionInCookie(HttpCookieCollection cookies)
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

        ///// <summary>
        ///// 退出登录身份
        ///// </summary>
        //public static void SignOut()
        //{
        //    //设置跨域
        //    System.Web.HttpContext.Current.Response.Headers.Set("P3P", "CP='IDC DSP COR ADM DEVi TAIi PSA PSD IVAi IVDi CONi HIS OUR IND CNT'");
        //    FormsAuthentication.SignOut();
        //    HttpContextData.Token = null;
        //}

        /// <summary>
        /// 判断当前用户是否有权限操作相应集团
        /// </summary>
        /// <param name="mallGroupId">集团ID</param>
        /// <returns></returns>
        public static bool CheckMallGroupPermission(long mallGroupId)
        {
            var flag = false;
            var cmsUser = GetLoginUser();

            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                || (cmsUser.GroupIDList != null && cmsUser.GroupIDList.Contains(mallGroupId));

            return flag;
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public static bool CheckMallPermission(long mallId)
        {
            var flag = false;
            var cmsUser = GetLoginUser();
            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                || (cmsUser.MallIDList != null && cmsUser.MallIDList.Contains(mallId));

            return flag;
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商家
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="shopId">商户ID</param>
        /// <returns></returns>
        public static bool CheckShopPermission(long mallId, long shopId)
        {
            var flag = true;
            var cmsUser = GetLoginUser();
            flag = cmsUser.IdentityType == CMSUserType.InnerUser
                            || (cmsUser.ShopIDList != null && cmsUser.ShopIDList.Contains(shopId))
                            || (
                                    (cmsUser.IdentityType == CMSUserType.MallUser ||
                                    cmsUser.IdentityType == CMSUserType.GroupMallUser ||
                                    cmsUser.IdentityType == CMSUserType.MallGroupUser ||
                                    cmsUser.IdentityType == CMSUserType.OperatingUser) &&
                                    cmsUser.MallIDList != null &&
                                    cmsUser.MallIDList.Contains(mallId)
                               );

            return flag;
        }

    }
}
