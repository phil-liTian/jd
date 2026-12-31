using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    /// <summary>
    /// 通过退款订单号查询退款订单信息
    /// </summary>
    public class QueryRefundOrderRequest: UserRequestBase
    {
        /// <summary>
        /// 退款订单号Id
        /// </summary>
        public string RefundOrderId { get; set; }
    }
}
