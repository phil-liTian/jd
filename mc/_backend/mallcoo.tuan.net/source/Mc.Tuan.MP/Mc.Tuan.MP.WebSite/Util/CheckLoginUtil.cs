using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Util
{
    /// <summary>
    /// 权限
    /// </summary>
    public class CheckLoginUtil
    {
        /// <summary>
        /// 获取登录用户
        /// </summary>
        /// <returns></returns>
        public static CMSUserSModel GetLoginUser()
        {
            return WebSiteAuth.GetLoginUser();
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(params TuanPermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: WebConfig.CurrentSiteID);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(TuanPermissionList permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: WebConfig.CurrentSiteID);
        }
    }
}