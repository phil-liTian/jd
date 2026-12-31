using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth
{
    /// <summary>
    /// 绑定商户用户解绑
    /// </summary>
    public class UnBindMPUserRequest : RequestModel
    {
        /// <summary>
        /// 第三方账户ID
        /// </summary>
        public string AccountID { get; set; }
    }
}
