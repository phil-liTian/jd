using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.AppAuth.Request
{
    /// <summary>
    /// 修改密码请求
    /// </summary>
    public class UpdatePasswordRequest : RequestModel
    {
        /// <summary>
        /// 是否首次登录
        /// </summary>
        public bool IsFirstLogin { get; set; }
        /// <summary>
        /// 旧密码
        /// </summary>
        public string OldPassword { get; set; }
        /// <summary>
        /// 新密码
        /// </summary>
        public string NewPassword { get; set; }
        /// <summary>
        /// 新密码确认
        /// </summary>
        public string ConfirmNewPassword { get; set; }
    }
}
