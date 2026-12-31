using Mc.Tuan.TaskLib.Abstract;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.TaskLib.Storage.Mongo
{
    [BsonIgnoreExtraElements]
    public class TaskEntity : TaskRunInfo, IEntity<string>
    {
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpireTime { get; set; }

        [BsonId]
        public string ID
        {
            get { return RunId; }
            set { RunId = value; }
        }
    }
}
