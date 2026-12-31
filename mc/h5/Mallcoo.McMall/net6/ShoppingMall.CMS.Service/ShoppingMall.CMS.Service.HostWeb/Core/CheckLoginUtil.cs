using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Bson.IO;

namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    /// <summary>
    /// 
    /// </summary>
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
        public static bool IsHasPermission(ShoppingMall.Enum.PermissionType[] permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: string.Join(",", permissionName), siteID: 14);
        }


        /// <summary>
        /// 判断指定用户是否有权限
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsAppointHasPermission(long userID, ShoppingMall.Enum.PermissionType permissionName)
        {
            return AuthAPIClient.GetInstance.AppointHavePermission(userID: userID, permission: permissionName.ToString(), siteID: 14);
        }

        /// <summary>
        /// 判断当前用户是否有权限
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public static bool IsHasPermission(ShoppingMall.Enum.PermissionType permissionName)
        {
            return AuthAPIClient.GetInstance.HavePermission(permission: permissionName.ToString(), siteID: 14);
        }


        /// <summary>
        /// 判断用户是否超级管理员
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="rid"></param>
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
            return AuthAPIClient.GetInstance.GetUserPermission(siteID: 14);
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
                if (user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser || (user?.MallIDList.Contains(mallID.Value)??false))
                {
                    flag = true;
                }
            }
            //内部账号不处理
            if (user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                flag = true;
            }
            //运营账号暂不处理
            if ((!mallID.HasValue || mallID == 0) && user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                flag = true;
            }
            return flag;
        }

        public static bool CheckCurrentUserHasPCLPermission(CMSUserSModel user = null)
        {
            bool flag = false;
            if (user == null)
            {
                user = GetLoginUser();
            }
            //内部账号不处理
            if (user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                flag = true;
            }
            //运营账号暂不处理
            if (user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                flag = true;
            }
            return flag;
        }

        /// <summary>
        /// 判断用户是否有商场权限
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool CheckCurrentUserHasGroupPermission(long? groupID, CMSUserSModel user = null)
        {
            bool flag = false;
            if (user == null)
            {
                user = GetLoginUser();
            }
            if (groupID.HasValue && groupID > 0)
            {
                if (user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser || (user?.GroupIDList.Contains(groupID.Value) ?? false))
                {
                    flag = true;
                }
            }
            //内部账号不处理
            if (user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                flag = true;
            }
            //运营账号暂不处理
            if ((!groupID.HasValue || groupID == 0) && user?.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.OperatingUser)
            {
                flag = true;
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
