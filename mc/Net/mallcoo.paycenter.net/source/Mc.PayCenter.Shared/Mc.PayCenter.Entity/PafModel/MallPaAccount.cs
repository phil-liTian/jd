using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PafModel
{
    [BsonIgnoreExtraElements]
    public class MallPaAccount:IEntity<long>
    {
        /// <summary>
        /// key mallId
        /// </summary>
       [BsonId]
        public long ID { get; set; }
        public string MerchantId { get; set; }
        public string MallName { get; set; }
        public string PrivateKey { get; set; }
        public string PublicKey { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public long UpdateUserId { get; set; }
        public string UpdatorName { get; set; }
        public string ChannelId { get; set; }
    }
}
