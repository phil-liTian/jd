using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    [BsonIgnoreExtraElements]
    public class WxMiniAppLogInfo : BaseEntity, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallId { get; set; }

        public string Version { get; set; }

        public long UserId { get; set; }

        public string UUID { get; set; }

        public string PagePath { get; set; }

        public string LogInfo { get; set; }

        public string SystemInfo { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OccurrenceTime { get; set; }
 
    }
}
