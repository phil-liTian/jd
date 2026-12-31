using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity.TaskModel
{
    /// <summary>
    /// 发送团购提醒消息任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendGroupMsgTask:IEntity<String>
    {
        /// <summary>
        /// ID {tid}_{uid}
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        public long MallId { get; set; }
        public long UserId { get; set; }
        public long TuanId { get; set; }
        public string UserName { get; set; }
        public string TuanName { get; set; }
        public string ErrMsg { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }
        public int RetryCount { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        public int Interval { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public bool Enabled { get; set; }
        public TaskState State { get; set; } 
    }
}
