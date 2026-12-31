using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Util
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
        public static bool IsHasPermission(PermissionList[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: CommonBLL.CurrentSiteID);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(PermissionList[] permissionName, int siteId)
        {
            if (siteId == 0)
                siteId = CommonBLL.CurrentSiteID;
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: siteId);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(PermissionList permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: CommonBLL.CurrentSiteID);
        }

        public static bool IsHasPermission(PermissionList permissionName, int siteId)
        {
            if (siteId == 0)
                siteId = CommonBLL.CurrentSiteID;
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: siteId);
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
            return AuthAPIClient.GetInstance.GetUserPermission(siteID: CommonBLL.CurrentSiteID);
        }

        /// <summary>
        /// 获取用户权限
        /// </summary>
        /// <returns></returns>
        public static List<PermissionsModel> GetUserPermission(int SiteID)
        {
            return AuthAPIClient.GetInstance.GetUserPermission(SiteID);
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
        /// 根据用户名查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static List<CMSUserSModel> GetAllCMSUserByName(string userName)
        {
            return AuthAPIClient.GetInstance.GetAllCMSUserByName(userName: userName);
        }

        /// <summary>
        /// 根据手机号查询
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static List<CMSUserSModel> GetAllCMSUserByMobile(string mobile)
        {
            return AuthAPIClient.GetInstance.GetAllCMSUserByMobile(mobile: mobile);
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