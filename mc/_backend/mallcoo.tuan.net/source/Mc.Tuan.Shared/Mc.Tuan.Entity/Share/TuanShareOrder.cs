using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity.Share
{
    /// <summary>
    /// 团购分账单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TuanShareOrder : IEntity<String>
    {
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 团购订单编号
        /// </summary>
        public string TuanOrderId { get; set; }

        /// <summary>
        /// 支付中心分账单号
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 支付中心分账成功流水单号
        /// </summary>
        public string PayShareFlowId { get; set; }

        /// <summary>
        /// 渠道分账单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }

        /// <summary>
        /// 核销商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 分账收款商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账收款商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 商户分账金额(分)
        /// </summary>
        public long ShareAmount { get; set; }

        /// <summary>
        /// 分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账
        /// </summary>
        public TuanShareStatus ShareStatus { get; set; }


        /// <summary>
        /// 团购分账类型
        /// </summary>
        public TuanShareType ShareType { get; set; }

        /// <summary>
        /// 分账错误描述，冗余，暂时不提供分账失败状态
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///分账完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShareSuccessTime { get; set; }

        /// <summary>
        ///修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
