using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 分账表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProfitSharingOrder : IAutoIncr<long>
    {
        /// <summary>
        /// Key 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户分账订单号，SO
        /// </summary>
        public string SharingOrderId { get; set; }

        /// <summary>
        /// 合并订单号
        /// </summary>
        public string CombineOrderId { get; set; }

        /// <summary>
        /// 业务分账订单号
        /// </summary>
        public string SharingOrderNo { get; set; }

        /// <summary>
        /// 支付单
        /// </summary>
        public string PaymentOrderId { get; set; }

        /// <summary>
        /// 分账数据
        /// </summary>
        public List<SharingData> SharingData { get; set; }

        /// <summary>
        /// 第三方交易流水号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 分账状态
        /// </summary>
        public ShareStatus ShareStatus { get; set; }

        /// <summary>
        /// 收款方商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 收款方商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 原支付渠道
        /// </summary>
        public int Channel { get; set; }

    }

    public enum ShareStatus
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("None")]
        None,

        /// <summary>
        /// 开始分账
        /// </summary>
        [Description("开始分账")]
        Begin,
        /// <summary>
        /// 受理成功 
        /// </summary>
        [Description("受理成功 ")]
        ACCEPTED,
        /// <summary>
        /// 处理中 
        /// </summary>
        [Description("处理中 ")]
        PROCESSING,
        /// <summary>
        /// 分账成功 
        /// </summary>
        [Description("分账成功 ")]
        FINISHED,

        /// <summary>
        /// 处理失败，已关单
        /// </summary>
        [Description("处理失败，已关单")]
        CLOSED
    }

    public enum ShareResult
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// 待分账
        /// </summary>
        [Description("待分账")]
        Pending = 1,

        /// <summary>
        /// 分账成功 
        /// </summary>
        [Description("分账成功")]
        Success = 2,

        /// <summary>
        /// 分账失败待调账 
        /// </summary>
        [Description("分账失败待调账")]
        adjust = 3,

        /// <summary>
        /// 已转回分账方
        /// </summary>
        [Description("已转回分账方")]
        returned = 4,

        /// <summary>
        /// 已关闭
        /// </summary>
        [Description("已关闭")]
        closed = 5,

    }

    /// <summary>
    /// 分账单条数据
    /// </summary>
    public class SharingData
    {
        /// <summary>
        /// 分账方商户ID
        /// </summary>
        public string SubMchId { get; set; }

        /// <summary>
        /// 分账金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 分账方名称
        /// </summary>
        public string SubMchName { get; set; }

        /// <summary>
        /// 分账描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 分账结果
        /// </summary>
        public ShareResult ShareResult { get; set; }

        /// <summary>
        /// 开始分账时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime FinishTime { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
