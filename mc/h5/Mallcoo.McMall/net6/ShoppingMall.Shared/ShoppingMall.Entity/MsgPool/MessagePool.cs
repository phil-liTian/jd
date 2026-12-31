using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.other;

namespace ShoppingMall.Entity.MsgPool
{

    /// <summary>
    /// 消息池
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MessagePool : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 消息类型 MessageType枚举
        /// </summary>
        public SubMessageType Type { get; set; }

        /// <summary>
        /// 关键标识 比如商品sku_id
        /// </summary>
        public string KeyID { get; set; }

        /// <summary>
        /// 消息体内容 json 字符串
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        private DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        private DateTime UpdateTime { get; set; }

        public MessagePool()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
