using ShoppingMall.CMS.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Security;
using CMSUserSModel = global::CMS.Auth.ServiceModel.CMSUserSModel;

namespace ShoppingMall.CMS.WebSite.Core
{
    /// <summary>
    /// 
    /// </summary>
    public class WebSiteCommon
    {
        /// <summary>
        /// 用code获取token
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static string GetTokenByCode(string code)
        {
            return AuthAPIClient.GetInstance.GetToken(code);
        }

        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <returns></returns>
        public static string GetToken()
        {
            string token = HttpContextData.Token;
            if (string.IsNullOrWhiteSpace(token))
            {
                token = System.Web.HttpContext.Current.User.Identity.Name;
                HttpContextData.Token = token;
            }
            return token;
        }

        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <returns></returns>
        public static void SetToken(string token)
        {
            HttpContextData.Token = token;
            //设置cookie，更新最后登陆时间和总登陆次数
            FormsAuthentication.SetAuthCookie(token, true);
        }

        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <returns></returns>
        public static void ClearToken()
        {
            HttpContextData.Token = null;
            //设置cookie，更新最后登陆时间和总登陆次数
            FormsAuthentication.SignOut();
        }

        /// <summary>
        /// 获取CMS用户信息
        /// </summary>
        /// <returns></returns>
        public static CMSUserSModel GetCMSUser()
        {
            var cmsUser = HttpContextData.CMSUser;
            if (cmsUser == null)
            {
                var token = GetToken();
                if (!string.IsNullOrWhiteSpace(token))
                {
                    cmsUser = AuthAPIClient.GetInstance.GetCMSUser(token);
                    if (cmsUser == null)
                    {
                        ClearToken();
                    }
                    HttpContextData.CMSUser = cmsUser;
                }
            }

            return cmsUser;
        }

        #region 默认公共参数

        /// <summary>
        /// 设置Api调用默认公共参数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mac"></param>
        /// <param name="uid"></param>
        /// <param name="utoken"></param>
        public static void SetDefaultParams()
        {
            var pDict = new Dictionary<string, string>();
            pDict.Add("_token", GetToken());

            HttpContextData.DefaultParameters = pDict;
        }

        #endregion
    }
}
