using System;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 退款单响应
    /// </summary>
    public class RefundResponse
    {
        /// <summary>
        /// 退款单ID
        /// </summary>
        public string RefundId { get; set; }
        /// <summary>
        /// 退款单号（业务系统）
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public string RefundState { get; set; }
        /// <summary>
        /// 支付单总金额
        /// </summary>
        public decimal PayOrderAmount { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 退款申请时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrMsg { get; set; }
        ///// <summary>
        ///// 退款原因
        ///// </summary>
        //public string RefundReson { get; set; }
        ///// <summary>
        ///// 转入手动退款原因
        ///// </summary>
        //public string ManualReson { get; set; }
        ///// <summary>
        ///// 手动退款单状态
        ///// </summary>
        //public ManualRefundState ManualState { get; set; }
        ///// <summary>
        ///// 手动退款处理时间
        ///// </summary>
        //public DateTime ProcessDate { get; set; }
        ///// <summary>
        ///// 手动退款单备注(取消的原因)
        ///// </summary>
        //public string ManualRemark { get; set; }
        ///// <summary>
        ///// 退款类型 （1系统自动退款，2申请退款）
        ///// </summary>
        //public RefundType RefundType { get; set; }
    }
}
