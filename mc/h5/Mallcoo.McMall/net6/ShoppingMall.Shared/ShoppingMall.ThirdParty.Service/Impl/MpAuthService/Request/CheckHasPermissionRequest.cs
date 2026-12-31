using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.MpAuthService.Request
{
    public class CheckHasPermissionRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 权限点名称
        /// </summary>
        public string PermissionName { get; set; }
    }
}
