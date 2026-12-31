using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MQ
{
    /// <summary>
    /// 消息订阅处理记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomMQRecordLog<TEntity> : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string MallType { get; set; }
        /// <summary>
        /// 队列名
        /// </summary>
        public string QueueName { get; set; }
        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 消息数据
        /// </summary>
        public TEntity Data { get; set; }
        /// <summary>
        /// 消息原文
        /// </summary>
        public string MsgData { get; set; }
    }
}
