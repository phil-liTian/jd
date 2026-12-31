using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace YiJia.Tenant.API.Util
{
    public class CheckLoginUtil
    {
        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissions">逗号分隔</param>
        /// <param name="siteID">站点编号</param>
        /// <returns></returns>
        public static bool IsHasPermission(string permissions,int siteID = 19)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissions, siteID: siteID);
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <returns></returns>
        public static List<PermissionsModel> GetUserPermission(int siteID = 19)
        {
            return AuthAPIClient.GetInstance.GetUserPermission(siteID: siteID);
        }
    }
}