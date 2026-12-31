using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth
{
    /// <summary>
    /// 检查指定手机号的用户是否有权限 接口回参
    /// </summary>
    public class CheckHasPermissionModel
    {
        /// <summary>
        /// 是否拥有权限
        /// </summary>
        public bool HasPermission { get; set; }

        /// <summary>
        /// 后台用户身份
        /// </summary>
        public CMSUserDTO CmsUserDto { get; set; }
    }
}
