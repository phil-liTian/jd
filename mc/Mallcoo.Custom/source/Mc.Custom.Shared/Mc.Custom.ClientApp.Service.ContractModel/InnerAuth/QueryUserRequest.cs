using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.InnerAuth
{
    /// <summary>
    /// 查询用户信息
    /// </summary>
    public class QueryMPUserRequest : RequestModel
    {
        /// <summary>
        /// 项目编号
        /// </summary>
        public long PrjID { get; set; }

        /// <summary>
        /// 用户编号
        /// </summary>
        public string AccountID { get; set; }

        /// <summary>
        /// 用户token
        /// </summary>
        public string Token { get; set; }
    }
}
