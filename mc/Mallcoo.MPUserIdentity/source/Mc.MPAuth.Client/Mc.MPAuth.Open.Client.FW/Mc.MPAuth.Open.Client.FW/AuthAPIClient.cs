using Mc.MPAuth.Open.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPAuth.Open.Client.FW
{
    /// <summary>
    /// 用户认证客户端-开放平台
    /// </summary>
    public class AuthAPIClient
    {
        /// <summary>
        /// 当前实例
        /// </summary>
        private static AuthAPIClient _instance = null;
        /// <summary>
        /// 获取当前实例
        /// </summary>
        public static AuthAPIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行AuthAPIClient.Init初始化方法");
                }
                return _instance;
            }
        }
        /// <summary>
        /// 注册实例
        /// </summary>
        /// <param name="appId">应用AppID</param>
        /// <param name="publicKey">应用公钥</param>
        /// <param name="privateKey">应用私钥</param>
        /// <param name="openapiUrl">开放平台接口服务地址</param>
        public static void Init(string appId, string publicKey, string privateKey, string openapiUrl)
        {
            //注册开放平台客户端
            OpenPlatform.Util.APIClient.Init(appId, publicKey, privateKey, openapiUrl);
            _instance = new AuthAPIClient();
        }
        /// <summary>
        /// 验证用户Token
        /// </summary>
        /// <returns></returns>
        public bool CheckUserToken(string token)
        {
            var param = new { UserToken = token };
            var response = Mc.OpenPlatform.Util.APIClient.GetInstance.Post("MpUser/BaseInfo/v3/CheckToken/",
                Newtonsoft.Json.JsonConvert.SerializeObject(param));
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<APIResponse>(response);
            return result.Code == 1;
        }

        /// <summary>
        /// 通过Token查询用户
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetUserByToken(string token)
        {
            var param = new { UserToken = token };
            var response = Mc.OpenPlatform.Util.APIClient.GetInstance.Post("MpUser/BaseInfo/v3/Get/ByToken/",
                Newtonsoft.Json.JsonConvert.SerializeObject(param));
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<APIResponse<CMSUserSModel>>(response);
            if (result.Code == 1 && result.Data != null)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 通过Token获取用户权限
        /// </summary>
        /// <returns></returns>
        public List<PermissionsModel> GetUserPermission(int siteId = 0)
        {
            var token = WebSiteAuth.GetToken();
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }
            var param = new { UserToken = token, SiteID = siteId };
            var response = Mc.OpenPlatform.Util.APIClient.GetInstance.Post("MpUser/BaseInfo/v3/Permission/GetList/",
                Newtonsoft.Json.JsonConvert.SerializeObject(param));
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<APIResponse<List<PermissionsModel>>>(response);
            if (result.Code == 1 && result.Data != null)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 校验用户权限
        /// </summary>
        /// <returns></returns>
        public bool CheckUserPermission(string permissionName, int siteId = 0)
        {
            var token = WebSiteAuth.GetToken();
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }
            var param = new { UserToken = token, PermissionName = permissionName, SiteID = siteId };
            var response = Mc.OpenPlatform.Util.APIClient.GetInstance.Post("MpUser/BaseInfo/v3/Permission/Check/",
                Newtonsoft.Json.JsonConvert.SerializeObject(param));
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<APIResponse<bool>>(response);
            if (result.Code == 1)
            {
                return result.Data;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 判断是否超级用户【开放平台默认返回false】
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="rid"></param>
        /// <returns></returns>
        public bool IsSuperModelAdmin(long userid, long rid = 0)
        {
            return false;
        }

        /// <summary>
        /// 获取CMSUser通过OpenUserID
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel GetCmsUserByID(long openUserId)
        {

            var param = new { OpenUserID = openUserId };
            var response = Mc.OpenPlatform.Util.APIClient.GetInstance.Post("MpUser/BaseInfo/v3/Get/ByOpenUserID/",
                Newtonsoft.Json.JsonConvert.SerializeObject(param));
            var result = Newtonsoft.Json.JsonConvert.DeserializeObject<APIResponse<CMSUserSModel>>(response);
            if (result.Code == 1 && result.Data != null)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }
    }
}
