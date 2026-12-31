using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Core
{
    public class CheckLoginUtil
    {
        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(params PermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: 32);
        }
    }
}