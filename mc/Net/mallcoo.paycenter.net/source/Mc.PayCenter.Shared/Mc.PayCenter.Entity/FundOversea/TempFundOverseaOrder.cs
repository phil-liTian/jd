using Mc.PayCenter.Enum.FundOversea;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.Entity.FundOversea
{
    /// <summary>
    /// 临时资金出境单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TempFundOverseaOrder : IEntity<string>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]

        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 临时出境单状态
        /// </summary>
        public TempFundOverseaOrderState TempFundOverseaOrderState { get; set; }

        /// <summary>
        /// 资金出境订单集合
        /// </summary>
        public List<FundOverseaOrderEntity> FundOverseaOrderList { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class FundOverseaOrderEntity
    {
        /// <summary>
        /// 资金出境订单订单号
        /// </summary>
        public string FundOverseaOrderId { get; set; }
        /// <summary>
        /// 出境金额
        /// </summary>
        public long Amount { get; set; }
    }
}
