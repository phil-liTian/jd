using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 手动退款流水
    /// </summary>
    [Table("manualrefundflow")]
    public class ManualRefundFlow
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        [Key]
        public string Id { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 应用系统ID
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        [MaxLength(64)]
        public string OrderNo { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal OrderAmount { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        [MaxLength(200)]
        public string RefundReson { get; set; }
        /// <summary>
        /// 退款失败原因（转入手动退款的原因）
        /// </summary>
        [MaxLength(500)]
        public string RefundFailDes { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        [MaxLength(20)]
        public string Channel { get; set; }
        /// <summary>
        /// 第三方退款流水
        /// </summary>
        [MaxLength(64)]
        public string RefundTransactionId { get; set; }
        /// <summary>
        /// 退款账号
        /// </summary>
        [MaxLength(64)]
        public string RefundSeller { get; set; }
        ///// <summary>
        ///// 退款处理人
        ///// </summary>
        //[MaxLength(20)]
        //public string Processer { get; set; }
        ///// <summary>
        ///// 退款人用户ID
        ///// </summary>
        //public long ProcessId { get; set; }
        /// <summary>
        /// 退款处理完成时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 收款人ID
        /// </summary>
        public string Buyer { get; set; }

    }
}
