using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    /// <summary>
    /// 访问API
    /// </summary>
    public static class AuthAPIUrlConfig
    {
        #region CMS用户

        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string User_Get = "User/Get";

        /// <summary>
        /// 判断是否具有次权限
        /// </summary>
        public const string Permission_HasPermission = "Permission/HasPermission?permissionName={0}";

        /// <summary>
        /// 判断是否具有次权限
        /// </summary>
        public const string Permission_GetUserPermission = "Permission/GetUserPermission";

        #endregion

    }
}
