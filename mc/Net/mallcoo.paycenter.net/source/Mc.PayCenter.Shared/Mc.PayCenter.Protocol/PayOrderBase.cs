using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付单信息父类
    /// </summary>
    public class PayOrderBase : RequestModel
    {
        /// <summary>
        /// MallId
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
    }
}
