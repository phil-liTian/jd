using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 异步分账结果
    /// </summary>
    public class AsyncShareOrderResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 分帐单列表
        /// </summary>
        public List<SharePaymentOrderResponse> ShareOrderList { get; set; }

    }

    /// <summary>
    /// 分帐单信息
    /// </summary>
    public class SharePaymentOrderResponse
    {
        /// <summary>
        /// 支付中心分账订单ID
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
    }
}


