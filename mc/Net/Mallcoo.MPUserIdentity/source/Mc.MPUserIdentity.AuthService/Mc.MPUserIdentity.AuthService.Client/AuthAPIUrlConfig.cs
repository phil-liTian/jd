using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.AuthService.Client
{
    public static class AuthAPIUrlConfig
    {
        #region CMS用户

        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string User_Get = "User/get";

        /// <summary>
        /// 登录方法
        /// </summary>
        public const string User_LoginIn = "User/LoginIn/?userName={0}&pwd={1}";

        /// <summary>
        /// 修改快捷方式
        /// </summary>
        public const string User_Modify_Shortcuts = "User/ModifyShortcuts";

        /// <summary>
        /// 修改微信ID
        /// </summary>
        public const string User_Modify_WXOpenID = "User/ModifyWeiXinOpenID/?uid={0}&weiXinOpenID={1}&lastLoginIP={2}";

        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string User_Get_ID = "User/GetByID/?userid={0}";
        /// <summary>
        /// 获取CMS用户详细信息
        /// </summary>
        public const string User_Get_Detail = "User/GetUserDetail/?userid={0}";

        /// <summary>
        /// 根据用户名称查询
        /// </summary>
        public const string User_Get_Name = "User/GetUserByName/?userName={0}";

        /// <summary>
        /// 根据用户名称查询所有用户
        /// </summary>
        public const string AllUser_Get_Name = "User/GetAllUserByName/?userName={0}";

        /// <summary>
        /// 根据手机号查询所有用户
        /// </summary>
        public const string AllUser_Get_Mobile = "User/GetAllUserByMobile/?mobile={0}";

        /// <summary>
        /// 判断用户名称是否存在
        /// </summary>
        public const string User_Dclare_Name = "User/IsUserNameExist/?userName={0}";

        /// <summary>
        /// 判断用户手机是否存在
        /// </summary>
        public const string User_Dclare_Mobile = "User/IsUserMobileExists/?mobile={0}";

        /// <summary>
        /// 判断角色名称是否存在
        /// </summary>
        public const string Dclare_RoleName = "User/GetRoleByName/?roleName={0}";

        /// <summary>
        /// 插入数据
        /// </summary>
        public const string User_Insert = "User/CmsUserAdd";

        /// <summary>
        /// 商场用户新增
        /// </summary>
        public const string Mall_UserIns = "User/MallUserAdd";

        /// <summary>
        /// 第三方认证新增
        /// </summary>
        public const string User_Insert2 = "User/CmsUserAdd2";

        /// <summary>
        /// 弱口令帐号列表
        /// </summary>
        public const string User_list = "User/CmsUserList";

        /// <summary>
        /// 判断Token是否有效
        /// </summary>
        public const string User_IsEffective = "User/IsEffective";

        /// <summary>
        /// 供应商新增
        /// </summary>
        public const string User_SupplierUserInsert = "User/SupplierUserInsert";

        /// <summary>
        /// 注销供应商(状态变为删除状态)
        /// </summary>
        public const string User_Del_Supplier = "User/SupplierDel?sid={0}&SupplierDel={1}";

        /// <summary>
        /// 根据用户
        /// </summary>
        public const string User_Get_Mid = "User/GetListByMidAPerName?mid={0}&siteID={1}&perName={2}";

        #endregion

        /// <summary>
        /// 获取商场或商家用户
        /// </summary>
        public const string MOrSName = "User/GetNameByID/?mallID={0}&shopID={1}";

        /// <summary>
        /// 登录地址
        /// </summary>
        public const string User_GetAcceptUrl = "User/GetAcceptUrl";

        /// <summary>
        /// 获取用户Token
        /// </summary>
        public const string AuthToken_GetByTicket = "AuthToken/GetByTicket";

        /// <summary>
        /// 获取用户Token
        /// </summary>
        public const string AuthToken_GetUserToken = "AuthToken/GetUserToken/?uid={0}&siteID={1}";
        /// <summary>
        /// 校验有效的用户Token
        /// </summary>
        public const string AuthToken_CheckUserToken = "AuthToken/CheckUserToken/?uid={0}";

        /// <summary>
        /// 查询用户权限
        /// </summary>
        public const string Permission_GetUserPermission = "Permission/GetUserPermission/?siteID={0}";

        /// <summary>
        /// 查询用户权限通过userid
        /// </summary>
        public const string Permission_GetUserPermissionByUserId = "user/getPermissionById?userId={0}&siteId={1}";

        /// <summary>
        /// 查看用户是否有权限
        /// </summary>
        public const string Has_Permission_Get = "Permission/HasPermission?permissionName={0}&siteID={1}";

        /// <summary>
        /// 数组判断用户权限返回权限名称
        /// </summary>
        public const string Name_List_Get = "Permission/DeclareUserHasPermission?permissionName={0}&siteID={1}";

        /// <summary>
        /// 查看指定用户是否有权限
        /// </summary>
        public const string Appoint_Has_Permission_Get = "Permission/AppointHasPermission?userID={0}&permissionName={1}&siteID={2}";

        /// <summary>
        /// 是否超级用户
        /// </summary>
        public const string IsSupperAdmin = "User/IsSuperAdmin?userid={0}&rid={1}";

        /// <summary>
        /// 登出
        /// </summary>
        public const string Logout_Usert = "User/ClearToken";

        /// <summary>
        /// 当前平台（当前商场或商户）
        /// </summary>
        public const string Platform_GetInfo = "Platform/GetInfo?shopId={0}&mallId={1}&mgroupId={2}";

        /// <summary>
        /// 修改用户信息(修改某个字段)
        /// </summary>
        public const string Modify_UserInfo = "User/ModifyUserInfo";

        /// <summary>
        /// 修改用户信息(修改用户真实姓名与手机号)
        /// </summary>
        public const string Modify_CmsUser = "User/ModifyCMSUser";

        /// <summary>
        /// 后台用户扫码微信回调
        /// </summary>
        public const string MpUserScanCode = "ScanCode/CallBackScanMPUserCode";

        /// <summary>
        /// 查询当前用户部分站点下拥有的权限点
        /// </summary>
        public const string Get_AuthorityBySiteIDList = "Permission/GetUserAuthorityListBySiteIDList";

        /// <summary>
        /// 查询当前用户部分站点下拥有传递过来的站点中有权限的权限点
        /// </summary>
        public const string Get_Authority = "Permission/GetUserAuthorityList";

        /// <summary>
        /// 根据商场ID查询维保信息
        /// </summary>
        public const string GetMaintenanceByMallID = "Maintenance/GetByMallID?mallId={0}";

        /// <summary>
        /// 判断用户是否在有效期内
        /// </summary>
        public const string DeclareUserIsPassInValidCycle = "AuthConfig/IsPasswordEffect";

        /// <summary>
        /// 查询商场、商家用户列表
        /// </summary>
        public const string GetUserListByMID = "User/GetUserListByMID";
        /// <summary>
        /// 判断用户业务数据是否受限接口
        /// </summary>
        public const string User_IsDataControl = "User/IsDataControl?uid={0}&businessId={1}";
        /// <summary>
        /// 分页查询用户
        /// </summary>
        public const string SearchUser = "User/SearchUser";
    }
}