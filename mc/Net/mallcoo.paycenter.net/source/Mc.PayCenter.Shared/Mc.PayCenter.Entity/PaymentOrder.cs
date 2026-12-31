using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 支付单实体
    /// </summary>
    [Table("paymentorder")]
    public class PaymentOrder : IVersion
    {
        /// <summary>
        /// Key  支付单号
        /// </summary>
        [Key]
        public string Id { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        [MaxLength(64)]
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付成功时的账号
        /// </summary>
        [MaxLength(64)]
        public string SellerId { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 可退余额
        /// </summary>
        public decimal RefundableAmonut { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 订单描述
        /// </summary>
        [MaxLength(200)]
        public string OrderDes { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState PayState { get; set; }
        /// <summary>
        /// 交易发起人
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        [MaxLength(64)]
        public string TransactionId { get; set; }
        /// <summary>
        /// 支付完成时跳转页面
        /// </summary>
        [MaxLength(200)]
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 支付账号版本(回调时写入)
        /// </summary>
        public int PayAccountVersion { get; set; }
        /// <summary>
        /// 支付人ID
        /// </summary>
        [MaxLength(64)]
        public string Buyer { get; set; }
        /// <summary>
        /// 订单详情
        /// </summary>
        [MaxLength(500)]
        public string Body { get; set; }
        /// <summary>
        /// 支付账号ID
        /// </summary>
        [MaxLength(64)]
        public string AccountId { get; set; }
        /// <summary>
        /// 版本号（数据库乐观锁）
        /// </summary>
        [ConcurrencyCheck]
        public int Version { get; set; }

        /// <summary>
        /// 合并单号ID
        /// </summary>
        public string CombineOrderId { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        /// <summary>
        /// 是否通联主订单标记（主订单标记用于通联支付分账模式，主订单与合单表订单的id、金额等一样）：1 主订单，0 非主订单
        /// </summary>
        public int MainOrderFlag { get; set; }
    }
}
