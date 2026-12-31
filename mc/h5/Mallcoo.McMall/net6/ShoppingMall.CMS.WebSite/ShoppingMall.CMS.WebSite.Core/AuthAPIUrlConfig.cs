using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Core
{
    public static class AuthAPIUrlConfig
    {
        #region CMS用户

        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string User_Get = "user/get";

        #endregion

        /// <summary>
        /// 获取用户Token
        /// </summary>
        public const string AuthToken_Get = "AuthToken/Get";

        /// <summary>
        /// 查询用户权限
        /// </summary>
        public const string Permission_GetUserPermission = "Permission/GetUserPermission";

        /// <summary>
        /// 查询所有权限
        /// </summary>
        public const string Permission_Get = "Permission/GetUserPermission";

        /// <summary>
        /// 查看用户是否有权限
        /// </summary>
        public const string Has_Permission_Get = "Permission/HasPermission?permissionName={0}";
        
        /// <summary>
        /// 登出
        /// </summary>
        public const string Logout_Usert = "User/ClearToken";

    }
}
