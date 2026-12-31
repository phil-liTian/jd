using Mc.PayCenter.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 支付合单订单信息
    /// </summary>
    [Table("combinePaymentOrder")]
    public class CombinePaymentOrder
    {
        /// <summary>
        /// Key  支付单号
        /// </summary>
        [Key]
        public string Id { get; set; }

        /// <summary>
        /// 支付成功时的账号
        /// </summary>
        [MaxLength(64)]
        public string SellerId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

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
        /// 支付完成时跳转页面
        /// </summary>
        [MaxLength(200)]
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 支付人ID
        /// </summary>
        [MaxLength(64)]
        public string Buyer { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PaymentTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        [MaxLength(64)]
        public string CombineOrderNo { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 支付订单列表
        /// </summary>
        [ScaffoldColumn(false)]
        public List<PaymentOrder> PaymentOrderList { get; set; }

        /// <summary>
        /// 平台服务商ID
        /// </summary>
        public long SPAccountId { get; set; }

        /// <summary>
        /// 支付账号ID
        /// </summary>
        [MaxLength(64)]
        public string AccountId { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }
    }
}
