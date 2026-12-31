using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService.Client
{
    internal static class AuthAPIUrlConfig
    {
        #region CMS用户

        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string User_Get = "user/get";

        /// <summary>
        /// 登录方法
        /// </summary>
        public const string User_LoginIn = "user/loginIn/?userName={0}&pwd={1}";

        /// <summary>
        /// 修改快捷方式
        /// </summary>
        public const string User_Modify_Shortcuts = "user/modifyShortcuts";
        /// <summary>
        /// 修改微信ID
        /// </summary>
        public const string User_Modify_WXOpenID = "user/modifyWeiXinOpenId/?uId={0}&weiXinOpenId={1}&lastLoginIp={2}";
        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string User_Get_ID = "user/getById/?userId={0}";
        /// <summary>
        /// 获取CMS用户详细信息
        /// </summary>
        public const string User_Get_Detail = "user/getUserDetail/?userId={0}";

        /// <summary>
        /// 根据用户名称查询
        /// </summary>
        public const string User_Get_Name = "user/getUserByName/?userName={0}";

        /// <summary>
        /// 根据用户名称查询所有用户
        /// </summary>
        public const string AllUser_Get_Name = "user/getAllUserByName/?userName={0}";

        /// <summary>
        /// 根据手机号查询所有用户
        /// </summary>
        public const string AllUser_Get_Mobile = "user/getAllUserByMobile/?mobile={0}";

        /// <summary>
        /// 判断用户名称是否存在
        /// </summary>
        public const string User_Dclare_Name = "user/isUserNameExist/?userName={0}";

        /// <summary>
        /// 判断用户手机是否存在
        /// </summary>
        public const string User_Dclare_Mobile = "user/isUserMobileExists/?mobile={0}";

        /// <summary>
        /// 判断角色名称是否存在
        /// </summary>
        public const string Dclare_RoleName = "user/getRoleByName/?roleName={0}";

        /// <summary>
        /// 插入数据
        /// </summary>
        public const string User_Insert = "user/cmsUserAdd";

        /// <summary>
        /// 商场用户新增
        /// </summary>
        public const string Mall_UserIns = "user/mallUserAdd";

        /// <summary>
        /// 弱口令帐号列表
        /// </summary>
        public const string User_list = "User/CmsUserList";

        /// <summary>
        /// 判断Token是否有效
        /// </summary>
        public const string User_IsEffective = "user/isEffective";

        /// <summary>
        /// 供应商新增
        /// </summary>
        public const string User_SupplierUserInsert = "user/supplierUserInsert";

        /// <summary>
        /// 注销供应商(状态变为删除状态)
        /// </summary>
        public const string User_Del_Supplier = "User/SupplierDel?sid={0}&SupplierDel={1}";

        /// <summary>
        /// 通过权限点查用户
        /// </summary>
        public const string User_Get_Mid = "user/getListByMidAndPerName?mid={0}&siteID={1}&perName={2}";

        #endregion

        /// <summary>
        /// 获取用户Token
        /// </summary>
        public const string AuthToken_GetByTicket = "authToken/getByTicket";

        /// <summary>
        /// 获取用户Token
        /// </summary>
        public const string AuthToken_GetUserToken = "authToken/getUserToken/?uid={0}&siteId={1}";
        /// <summary>
        /// 校验有效的用户Token
        /// </summary>
        public const string AuthToken_CheckUserToken = "authToken/checkUserToken/?uid={0}";

        /// <summary>
        /// 查询用户权限
        /// </summary>
        public const string Permission_GetUserPermission = "permission/getUserPermission/?siteId={0}";

        /// <summary>
        /// 查看用户是否有权限
        /// </summary>
        public const string Has_Permission_Get = "permission/hasPermission?permissionName={0}&siteId={1}";

        /// <summary>
        /// 数组判断用户权限返回权限名称
        /// </summary>
        public const string Name_List_Get = "permission/declareUserHasPermission?permissionName={0}&siteId={1}";

        /// <summary>
        /// 查看指定用户是否有权限
        /// </summary>
        public const string Appoint_Has_Permission_Get = "permission/appointHasPermission?userId={0}&permissionName={1}&siteId={2}";

        /// <summary>
        /// 是否超级用户
        /// </summary>
        public const string IsSupperAdmin = "user/isSuperAdmin?userId={0}&roleId={1}";

        /// <summary>
        /// 登出
        /// </summary>
        public const string Logout_Usert = "user/clearToken";

        /// <summary>
        /// 当前平台（当前商场或商户）
        /// </summary>
        public const string Platform_GetInfo = "platform/getInfo?shopId={0}&mallId={1}&mgroupId={2}";

        /// <summary>
        /// 修改用户信息(修改某个字段)
        /// </summary>
        public const string Modify_UserInfo = "user/modifyUserInfo";

        /// <summary>
        /// 修改用户信息(修改用户真实姓名与手机号)
        /// </summary>
        public const string Modify_CmsUser = "user/modifyUserInfo";

        /// <summary>
        /// 后台用户扫码微信回调
        /// </summary>
        public const string MpUserScanCode = "scanCode/callBackScanMpUserCode";

        /// <summary>
        /// 查询当前用户部分站点下拥有的权限点
        /// </summary>
        public const string Get_AuthorityBySiteIDList = "permission/getUserAuthorityListBySiteIdList";

        /// <summary>
        /// 查询当前用户部分站点下拥有传递过来的站点中有权限的权限点
        /// </summary>
        public const string Get_Authority = "permission/getUserAuthorityList";

        /// <summary>
        /// 根据商场ID查询维保信息
        /// </summary>
        public const string GetMaintenanceByMallID = "maintenance/getByMallId?mallId={0}";

        /// <summary>
        /// 判断用户是否在有效期内
        /// </summary>
        public const string DeclareUserIsPassInValidCycle = "authConfig/isPasswordEffect";

        /// <summary>
        /// 分页查询用户
        /// </summary>
        public const string GetUserListByMID = "user/getUserListByMId";
        /// <summary>
        /// 判断用户业务控制
        /// </summary>
        public const string CheckDataControl = "user/isDataControl?uid{0}&businessId={1}";
    }
}
