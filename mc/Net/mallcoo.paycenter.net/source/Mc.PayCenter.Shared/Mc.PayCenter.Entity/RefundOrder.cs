using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 退款单
    /// </summary>
    [Table("refundorder")]
    public class RefundOrder
    {
        /// <summary>
        /// Key 退款单号
        /// </summary>
        [Key]
        public string Id { get; set; }
        /// <summary>
        /// 业务系统退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 业务系统订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        [MaxLength(64)]
        public string PayOrderId { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 退款账号appid
        /// </summary>
        [MaxLength(64)]
        public string AppId { get; set; }
        /// <summary>
        /// 第三方交易ID
        /// </summary>
        [MaxLength(64)]
        public string TransactionId { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public decimal OrderAmount { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [MaxLength(64)]
        public string MchId { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 申请者用户ID
        /// </summary>
        public long ApplyUser { get; set; }
        /// <summary>
        /// 审核人用户ID
        /// </summary>
        public long OperatorId { get; set; }
        /// <summary>
        /// 审核人姓名
        /// </summary>
        [MaxLength(20)]
        public string OperatorName { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState State { get; set; }
        /// <summary>
        /// 退款渠道（1微信，2支付宝）
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        [MaxLength(64)]
        public string RefundDes { get; set; }
        /// <summary>
        /// 退款类型（自动或申请）
        /// </summary>
        public RefundType RefundType { get; set; }
        /// <summary>
        /// 第三方退款流水号
        /// </summary>
        [MaxLength(64)]
        public string RefundTransactionId { get; set; }
        /// <summary>
        /// 应用系统ID
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        [MaxLength(64)]
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        [MaxLength(200)]
        public string ErrMsg { get; set; }
        /// <summary>
        /// 支付账号版本
        /// </summary>
        public int AccountVersion { get; set; }
        /// <summary>
        /// 支付人的邮箱
        /// </summary>
        [MaxLength(64)]
        public string Buyer { get; set; }
        /// <summary>
        /// 异常支付错误码
        /// </summary>
        public int ExceptionCode { get; set; }
        /// <summary>
        /// 支付账号ID
        /// </summary>
        [MaxLength(64)]
        public string AccountId { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        /// <summary>
        /// 通联主支付单ID
        /// </summary>
        [MaxLength(64)]
        public string MainPayOrderId { get; set; } = string.Empty;
    }
}
