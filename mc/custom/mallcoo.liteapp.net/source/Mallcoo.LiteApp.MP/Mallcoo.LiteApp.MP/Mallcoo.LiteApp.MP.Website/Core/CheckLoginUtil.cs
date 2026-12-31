using Mallcoo.LiteApp.Enum;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;

namespace Mallcoo.LiteApp.MP.Core
{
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
        public static bool IsHasPermission(params LiteAppPermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: WebConfig.CurrentSiteID);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(LiteAppPermissionList permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: WebConfig.CurrentSiteID);
        }
    }
}