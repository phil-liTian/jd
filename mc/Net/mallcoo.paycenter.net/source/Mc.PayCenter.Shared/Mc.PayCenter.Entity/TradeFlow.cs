using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 支付成功的交易流水
    /// </summary>
    [Table("tradeflow")]
    public class TradeFlow
    {
        /// <summary>
        /// key 第三方支付单号_channel
        /// </summary>
        [Key]
        public string Id { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        [MaxLength(64)]
        public string PayOrderId { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 收款账号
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
        [MaxLength(20)]
        public string TradeState { get; set; }
        /// <summary>
        /// 支付渠道（1微信，2支付宝）
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public decimal Amount { get; set; }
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
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 业务系统订单号
        /// </summary>
        public string OrderNo { get; set; }

        #region 新增字段，付款银行

        /// <summary>
        /// 付款银行类型
        /// </summary>
        public int BankType { get; set; }
        /// <summary>
        /// 银行信息
        /// </summary>
        public string BankInfo { get; set; }

        #endregion
    }
}
