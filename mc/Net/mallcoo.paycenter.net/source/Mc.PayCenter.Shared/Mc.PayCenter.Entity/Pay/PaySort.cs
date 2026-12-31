using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using Mc.PayCenter.Entity.PayChannels;

namespace Mc.PayCenter.Entity.Pay
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PaySort : IEntity<String>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallId { get; set; }
        public List<ChannelSort> ChannelInfoList { get; set; }
        public List<PayChannelGroup> GroupSorts { get; set; }
    }
    [BsonIgnoreExtraElements]
    public class ChannelSort
    {
        public int Channel { get; set; }

        public string GroupName { get; set; }
        public int SortID { get; set; }
    }
}
