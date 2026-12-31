using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BI
{
   public class CardMemberShipLevelCount : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long ElectronicMemberCount { get; set; }

        public long RespectingMemberCount { get; set; }

        public long PlatinumMemberCount { get; set; }

        public long MasonryMemberCount { get; set; }

        public long TotalCount { get; set; }

        /// <summary>
        /// BI数据时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Date { get; set; }
    }
}
