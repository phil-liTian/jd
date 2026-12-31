using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 退款交易流水
    /// </summary>
    [Table("refundflow")]
    public class RefundFlow
    {
        /// <summary>
        /// key 
        /// </summary>
        [Key]
        public string Id { get; set; }
        /// <summary>
        /// 退款单ID
        /// </summary>
        [MaxLength(64)]
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 退款账号
        /// </summary>
        [MaxLength(64)]
        public string SellerId { get; set; }
        /// <summary>
        /// 付款人（微信openid,支付宝邮箱）
        /// </summary>
        [MaxLength(64)]
        public string Buyer { get; set; }
        /// <summary>
        /// 交易状态（成功或失败）
        /// </summary>
        [MaxLength(64)]
        public string TradeState { get; set; }
        /// <summary>
        /// 支付渠道（1微信，2支付宝）
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 申请退款金额
        /// </summary>
        public decimal ReplyAmount { get; set; }

        /// <summary>
        /// 支付目标
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 支付方返回的交易ID
        /// </summary>
        [MaxLength(64)]
        public string TransactionId { get; set; }
        /// <summary>
        /// 第三方退款交易号
        /// </summary>
        [MaxLength(64)]
        public string RefundTradeNo { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }


    }
}
