using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class MallSpecialPayChannel:IEntity<long>
    {
        [BsonId]
        public long ID { get; set; }

        public string MallName { get; set; }
        public long UpdatorId { get; set; }
        public string UpdatorName { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }
        public List<PayChannel> SpecialChannels { get; set; }

        public MallSpecialPayChannel()
        {
            CreateTime = DateTime.Now;
            SpecialChannels=new List<PayChannel>();
        }
    }
}
