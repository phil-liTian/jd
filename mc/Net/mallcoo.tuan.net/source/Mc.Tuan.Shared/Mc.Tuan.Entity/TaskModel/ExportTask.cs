using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class ExportTask:IEntity<String>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        public string QueryModel { get; set; }
        public ExportEnum ExportType { get; set; }
        public TaskState Status { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public string Creator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CompletedTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        public long CreatorId { get; set; }
        public long MallId { get; set; }
        public string DownloadUrl { get; set; }
        public string ErrorMsg { get; set; }

        public void Failed(string errorMsg)
        {
            ErrorMsg = errorMsg;
            Status=TaskState.OutOfRetry;
            CompletedTime = DateTime.Now;
        }

        public void Success(string url)
        {
            Status=TaskState.Success;
            DownloadUrl = url;
            CompletedTime = DateTime.Now;
        }
    }
}
