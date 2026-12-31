using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.AppAuth.Request
{
    /// <summary>
    /// 小程序登录请求
    /// </summary>
    public class LoginRequest : RequestModel
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 登录密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 是否保持登录
        /// </summary>
        public bool IsPersistent { get; set; }
        /// <summary>
        /// 保持登录时间
        /// </summary>
        public int? PersistentDays { get; set; }
        /// <summary>
        /// 是否跨域
        /// </summary>
        public bool IsCrossDomain { get; set; }
    }
}
