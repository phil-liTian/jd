using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.MsgPool
{

    /// <summary>
    /// 消息分发表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Message : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 消息池表ID，MessagePool.Id
        /// </summary>
        public long MsgPoolID { get; set; }

        /// <summary>
        /// 消息类型 MessageType枚举
        /// </summary>
        public SubMessageType Type { get; set; }

        /// <summary>
        /// 请求次数，最多7次
        /// </summary>
        public long RequestCount { get; set; }

        /// <summary>
        /// 最后请求时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastRequestTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public Message()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public Message(long mallID, long msgPoolId, SubMessageType type)
            :this()
        {
            MallID = mallID;
            MsgPoolID = msgPoolId;
            Type = type;
        }
    }
}
