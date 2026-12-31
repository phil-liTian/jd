using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayCardUpgradeLog : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public long TaskID { get; set; }

        public int LogType { get; set; }

        public int Level { get; set; }

        public int Step { get; set; }

        public string Message { get; set; }

        public string Detail { get; set; }
        public string ManualOperationID { get; set; }

        public long OperatorID { get; set; }

        public string Operator { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public AliPayCardUpgradeLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
