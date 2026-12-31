using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.MP.WebSite.Core
{
    public class CheckLoginUtil
    {
        /// <summary>
        /// 是否登录
        /// </summary>
        /// <returns></returns>
        public static bool IsLogin()
        {
            return WebSiteAuth.IsLogin();
        }

        /// <summary>
        /// 获取登录用户
        /// </summary>
        /// <returns></returns>
        public static CMSUserSModel GetLoginUser()
        {
            return WebSiteAuth.GetLoginUser();
        }

        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <returns></returns>
        public static string GetToken()
        {
            return WebSiteAuth.GetToken();
        }

        /// <summary>
        /// 根据ID查询用户
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static CMSUserSModel GetUserByID(long userId)
        {
            return AuthAPIClient.GetInstance.GetCmsUserByID(userId: userId);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(params PermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: 18);
        }


        /// <summary>
        /// 判断当前用户是否有权限(商户)
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasShopPermission(params PermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: 2);
        }

        /// <summary>
        /// 判断指定用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsAppointHasPermission(long userID, PermissionList permissionName)
        {
            return AuthAPIClient.GetInstance.AppointHavePermission(userID: userID, permission: permissionName.ToString(), siteID: 18);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(PermissionList permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: 18);
        }

        public static List<string> GetNameListByPName(params PermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.GetNameListByPermissionName(permissionList: string.Join(",", permissionName), siteID: 18);
        }

        /// <summary>
        /// 判断用户是否超级管理员
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static bool IsSupperAdmin(long userId, long rid = 0)
        {
            return AuthAPIClient.GetInstance.IsSuperModelAdmin(userid: userId, rid: rid);
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <returns></returns>
        public static List<PermissionsModel> GetUserPermission()
        {
            return AuthAPIClient.GetInstance.GetUserPermission(siteID: 18);
        }

        /// <summary>
        /// 判断用户名是否存在
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static bool IsUserNameExists(string userName)
        {
            return AuthAPIClient.GetInstance.UserNameIsExists(userName: userName);
        }

        /// <summary>
        /// 根据用户名查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static CMSUserSModel GetUserByName(string userName)
        {
            return AuthAPIClient.GetInstance.GetCMSUserByName(userName: userName);
        }

        /// <summary>
        /// 获取单商场用户
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="perName"></param>
        /// <param name="siteid"></param>
        /// <returns></returns>
        public static List<CMSUserSModel> GetMallUserByMID(long mid, string perName, int siteid = 18)
        {
            return AuthAPIClient.GetInstance.GetMallUser(mid: mid, perName: perName, siteID: siteid);
        }

        /// <summary>
        /// 根据角色名称查询
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        public static RoleModel GetRoleByName(string roleName)
        {
            return AuthAPIClient.GetInstance.GetRoleByName(roleName: roleName);
        }

        /// <summary>
        /// 用户手机号是否存在
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static bool UserMobileIsExists(string mobile)
        {
            return AuthAPIClient.GetInstance.UserMobileIsExists(mobile: mobile);
        }

        /// <summary>
        /// 判断用户是否有商场权限
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool CheckCurrentUserHasMallPermission(long? mallID, CMSUserSModel user = null)
        {
            bool flag = false;
            if (user == null)
            {
                user = GetLoginUser();
            }
            if (mallID.HasValue && mallID > 0)
            {
                if (user.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser || user.MallIDList.Contains(mallID.Value))
                {
                    flag = true;
                }
            }
            return flag;
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public static bool CmsUserInsert(CMSUserSModel cmsUser)
        {
            return AuthAPIClient.GetInstance.CmsUserInsert(cmsUser: cmsUser);
        }

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        public static bool Logout()
        {
            return AuthAPIClient.GetInstance.Logout();
        }
    }
}