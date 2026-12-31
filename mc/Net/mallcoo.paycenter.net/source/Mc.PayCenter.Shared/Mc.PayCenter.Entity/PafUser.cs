using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    [BsonIgnoreExtraElements]
    public class PafUser:IEntity<String>
    {
        /// <summary>
        /// key  mallid_userid
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        public long MallId { get; set; }
        public long UserId { get; set; }
        public string PafToken { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public string CustomerName { get; set; }
        public string IdentityNumber { get; set; }
        public string Mobile { get; set; }
        public string Uid { get; set; }
        public string UnionId { get; set; }
        public string McOpenId { get; set; }
    }
}
