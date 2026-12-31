using System.Collections.Generic;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 退款单日志
    /// </summary>
    public class RefundLogResponse
    {
        /// <summary>
        /// 支付中心退款单号
        /// </summary>
        public string RefundId { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 退款渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReson { get; set; }
        /// <summary>
        /// 商场客服电话
        /// </summary>
        public string MallTel { get; set; }

        /// <summary>
        /// 退款日志
        /// </summary>
        public List<OrderLogResponse> Logs { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
    }
}
