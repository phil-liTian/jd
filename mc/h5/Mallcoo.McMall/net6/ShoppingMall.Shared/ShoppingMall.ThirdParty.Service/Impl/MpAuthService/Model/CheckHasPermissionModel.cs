using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.MpAuthService.Model
{
    public class CheckHasPermissionModel
    {
        /// <summary>
        /// 是否拥有权限
        /// </summary>
        public bool HasPermission { get; set; }

        /// <summary>
        /// 用户具体信息
        /// </summary>
        public CMSUserModel CmsUserDTO { get; set; }
    }
}
