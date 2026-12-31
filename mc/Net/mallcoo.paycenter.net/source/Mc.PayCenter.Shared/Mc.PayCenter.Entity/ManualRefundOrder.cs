using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 手动处理退款单
    /// </summary>
    [Table("manualrefundorder")]
    public class ManualRefundOrder 
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        [Key]
        public string Id { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///支付时的收款账号
        /// </summary>
        [MaxLength(64)]
        public string SellerId { get; set; }

        /// <summary>
        /// 应用系统ID
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 收款人用户ID
        /// </summary>
        public long ReciveUserId { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        [MaxLength(15)]
        public string UserPhone { get; set; }

        /// <summary>
        /// 收款人的第三方账号（微信号或支付宝账号）
        /// </summary>
        [MaxLength(64)]
        public string ReciveThirdId { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        [MaxLength(64)]
        public string OrderNo { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        [MaxLength(64)]
        public string TransactionId { get; set; }
        /// <summary>
        /// 第三方退款单号
        /// </summary>
        [MaxLength(64)]
        public string RefundTransactionId { get; set; }
        /// <summary>
        /// 退款渠道
        /// </summary>
        [MaxLength(20)]
        public string RefundChannel { get; set; }
        /// <summary>
        /// 退款账号
        /// </summary>
        [MaxLength(64)]
        public string RefundSellerId { get; set; }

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
        /// 退款状态
        /// </summary>
        public ManualRefundState State { get; set; }
        /// <summary>
        /// 手动退款单创建时间
        /// </summary>
        public DateTime CreateTime { get;set; }
        /// <summary>
        /// 退款完成时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 取消或完成退款备注
        /// </summary>
        [MaxLength(500)]
        public string Remark { get; set; }
        /// <summary>
        /// 退款处理时间
        /// </summary>
        public DateTime ProcessTime { get; set; }
        /// <summary>
        /// 操作员用户ID
        /// </summary>
        public long ProcessUserId { get; set; }
        /// <summary>
        /// 操作员姓名
        /// </summary>
        [MaxLength(20)]
        public string ProcesserName { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 退款方式(系统发起和申请退款)
        /// </summary>
        public RefundType RefundType { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }
    }
}
