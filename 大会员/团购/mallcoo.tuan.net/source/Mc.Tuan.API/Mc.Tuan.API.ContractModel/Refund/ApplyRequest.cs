using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    /// <summary>
    /// 申请退款请求
    /// </summary>
    public class ApplyRequest : UserRequestBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 订单详情号
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 退款理由
        /// </summary>
        public string RefundReason { get; set; }

        public int RefundNum { get; set; }

        public string RefundOrderId { get; set; }
    }
}
