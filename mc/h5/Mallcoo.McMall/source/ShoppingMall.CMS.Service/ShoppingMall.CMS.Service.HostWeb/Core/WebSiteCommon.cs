using ShoppingMall.CMS.Service.HostWeb.Core.APIClient;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMSUserSModel = global::CMS.Auth.ServiceModel.CMSUserSModel;
using ShoppingMall.Web.Util.Cache;

namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    /// <summary>
    /// 
    /// </summary>
    public class WebSiteCommon
    {
        /// <summary>
        /// 获取CMS用户信息
        /// </summary>
        /// <returns></returns>
        public static CMSUserSModel GetCMSUser()
        {
            var cmsUser = HttpContextData.CMSUser;
            if (cmsUser == null)
            {
                string token = HttpContextData.Token;
                if (!string.IsNullOrWhiteSpace(token))
                {
                    cmsUser = AuthAPIClient.GetInstance.GetCMSUser(token);
                    HttpContextData.CMSUser = cmsUser;
                }
            }

            return cmsUser;
        }

        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static void SetToken(string token)
        {
            HttpContextData.Token = token;
        }


        /// <summary>
        /// 判断是否具有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool HasPermission(PermissionType permissionName)
        {
            string token = HttpContextData.Token;
            var cache = System.Runtime.Caching.MemoryCache.Default;
            string cacheKey = string.Format("{0}-{1}", permissionName, HttpContextData.Token);
            var item = cache.Get(cacheKey);
            if (item != null)
            {
                return (bool)item;
            }
            else
            {
                var result = AuthAPIClient.GetInstance.HasPermission(permissionName);
                if (result.Code == global::CMS.Auth.Code.CodeEnum.Success)
                {
                    cache.AddOrGetExistingWithTimeout(cacheKey, result.Data, 300);
                    return result.Data;
                }
            }
            return false;
        }

        #region 默认公共参数

        /// <summary>
        /// 设置Api调用默认公共参数
        /// </summary>
        /// <param name="token"></param>
        public static void SetDefaultParams(string token)
        {
            var pDict = new Dictionary<string, string>();
            pDict.Add("_token", token);

            HttpContextData.DefaultParameters = pDict;
        }

        /// <summary>
        /// 是否有Token
        /// </summary>
        /// <returns></returns>
        public static bool HasToken()
        {
            if (string.IsNullOrWhiteSpace(HttpContextData.Token))
            {
                return false;
            }
            return true;
        }

        #endregion
    }
}
