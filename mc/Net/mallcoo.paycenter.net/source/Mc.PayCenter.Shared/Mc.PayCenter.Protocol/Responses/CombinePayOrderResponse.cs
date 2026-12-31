using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 合并下单的返回值
    /// </summary>
    public class CombinePayOrderResponse : PayOrderResponse
    {
        /// <summary>
        /// 
        /// </summary>
        public List<SubPaymentOrderResponse> PaymentOrderList { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class SubPaymentOrderResponse
    {
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
    }

    /// <summary>
    /// 支付单状态响应参数
    /// </summary>
    public class NewPayOrderStatus 
    {
        /// <summary>
        /// 合并支付单号
        /// </summary>
        public string CombinePayOrderId { get; set; }

        /// <summary>
        /// 子支付单号
        /// </summary>
        public List<PayOrderStatus> SubPayOrderStatus { get; set; }

    }
}
