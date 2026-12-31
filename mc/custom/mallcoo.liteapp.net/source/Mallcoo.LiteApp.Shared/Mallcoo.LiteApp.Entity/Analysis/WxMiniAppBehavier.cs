using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniAppBehavier : BaseEntity, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public string AppPath { get; set; }

        public long MallId { get; set; }

        public long UserId { get; set; }

        public string UUID { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OccurrenceTime { get; set; }
    }
}
