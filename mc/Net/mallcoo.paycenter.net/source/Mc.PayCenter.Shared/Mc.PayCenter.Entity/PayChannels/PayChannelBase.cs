using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.PayChannels
{
    [BsonIgnoreExtraElements]
    public class PayChannelBase
    {
        public string Updator { get; set; }
        public long UpdatorId { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
