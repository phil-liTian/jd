using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Sharing;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 分账单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingProfitOrder : IEntity<String>
    {
        /// <summary>
        /// 支付中心分账单号主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 分账渠道单号
        /// </summary>
        public string ChannelOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }

        /// <summary>
        /// 支付中心订单
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 分账流水Id
        /// </summary>
        public string ShareProfitFlowId { get; set; }
        /// <summary>
        /// 合单号
        /// </summary>
        public string CombineOrderId { get; set; }
        /// <summary>
        /// 分账合单号
        /// </summary>
        public string CombineSharingOrderId { get; set; }
        /// <summary>
        /// 应用系统ID
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 分账类型
        /// </summary>
        public ProfitShareType ShareType { get; set; }

        /// <summary>
        /// 分账收款商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账收款商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 分账收款方(商户名称)
        /// </summary>
        public string MerchantName { get; set; }
        /// <summary>
        /// 分账出资方商户Id
        /// </summary>
        public long FinancedMchId { get; set; }
        /// <summary>
        /// 分账出资方商户号
        /// </summary>
        public string FinancedMchNo { get; set; }
        /// <summary>
        /// 归属商户Id
        /// </summary>
        public long BelongMchId { get; set; }
        /// <summary>
        /// 分账金额，分为单位
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 可退分账余额，分为单位
        /// </summary>
        public long RefundableAmonut { get; set; }
        /// <summary>
        /// 分账描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 分账状态
        /// </summary>
        public SharingProfitStatus ShareStatus { get; set; }

        /// <summary>
        /// 分账检查状态
        /// </summary>
        public SharingCheckStatus ShareCheckStatus { get; set; }
        /// <summary>
        /// 分账完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 分账明细单号
        /// </summary>
        public string DetailId { get; set; }
        /// <summary>
        /// 分账业务订单号，如果传入需要分账，如果业务需要关心分账结构，请务必传，否则随机生成
        /// </summary>
        public string ShareOrderNo { get; set; }
        /// <summary>
        /// 开票状态
        /// </summary>
        public InvoiceStatus InvoiceStatus { get; set; }

        /// <summary>
        /// 完结分账状态
        /// </summary>
        public SharingStatus FinishSharingStatus { get; set; }
        /// <summary>
        ///订单支付完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 完结分账时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishSharingTime { get; set; }
        /// <summary>
        /// 分账成功流水Id
        /// </summary>
        public string ShareFlowId { get; set; }
        /// <summary>
        /// 是否能够重试
        /// </summary>
        public bool IsCanRetry { get; set; }
        /// <summary>
        /// 异步创建分账单
        /// </summary>
        public bool AsyncCreate { get; set; }

        /// <summary>
        /// 锁定表（目前仅用于判断通联退款）
        /// </summary>
        public bool Locked { get; set; }
    }
}
