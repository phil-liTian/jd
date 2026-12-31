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
    public class TicketLog : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        public long TicketID { get; set; }

        public string ShopName { get; set; }

        public long UID { get; set; }

        public string UserName { get; set; }

        public string Mobile { get; set; }

        public bool IsSuccess { get; set; }

        public string Msg { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
