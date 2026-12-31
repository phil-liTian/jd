using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PafModel
{
    /// <summary>
    /// 平安付线下支付单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PafPayOrder:IEntity<String>
    {
        [BsonId]
        public string ID { get; set; }
        public long  MallId { get; set; }
        public long  UserId { get; set; }
        public long ShopId { get; set; }
        public string PostId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TradeTime { get; set; }
    }
}
