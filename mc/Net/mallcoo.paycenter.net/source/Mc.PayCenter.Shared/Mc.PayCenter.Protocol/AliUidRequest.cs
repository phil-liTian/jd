using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付用户ID获取 请求参数
    /// </summary>
    public class AliUidRequest:RequestModel
    {
        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 页面取到的支付宝auth_code
        /// </summary>
        public string Code { get; set; }
    }
}
