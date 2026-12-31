using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity.DevConfig
{
    [BsonIgnoreExtraElements]
    public class DevConfigAccount : IEntity<long>
    {
        [BsonId]
        public long ID { get; set; }
        public string Account { get; set; }
        public string AccountKey { get; set; }
        public List<string> Tools { get; set; } = new List<string>();
        public bool Enabled { get; set; }
        public long Revision { get; set; }
        public long CreatedByID { get; set; }
        public string CreatedBy { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public List<DevConfigPermissionChange> Changes { get; set; } = new List<DevConfigPermissionChange>();
    }

    public class DevConfigPermissionChange
    {
        public string Action { get; set; }
        public long OperatorID { get; set; }
        public string Operator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }
        public List<string> BeforeTools { get; set; }
        public List<string> AfterTools { get; set; }
        public bool BeforeEnabled { get; set; }
        public bool AfterEnabled { get; set; }
    }
}
