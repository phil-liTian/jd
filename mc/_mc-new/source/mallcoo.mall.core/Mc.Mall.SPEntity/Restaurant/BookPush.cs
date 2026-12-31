using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class BookPush : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        public long ShopBookID { get; set; }

        public string ThirdPartyShopID { get; set; }

        public int Status { get; set; }

        public long Time { get; set; }

        public QueuePlatForm Platform { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 0：未处理，1：已处理，2：已忽略
        /// </summary>
        public int RecordStatus { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public BookPush()
        {
            CreateTime = DateTime.Now;
        }
    }
}
