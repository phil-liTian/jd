using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Util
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
        public static bool IsHasPermission(params PayCenterPermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: WebConfig.CurrentSiteID);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(PayCenterPermissionList permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: WebConfig.CurrentSiteID);
        }

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }
    }
}