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
    /// 消息历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MessageHistory : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 分销商表Id
        /// </summary>
        public long MallID{ get; set; }

        /// <summary>
        /// 消息池表ID，MessagePool.Id
        /// </summary>
        public long MsgPoolId{ get; set; }

        /// <summary>
        /// 消息类型 MessageType枚举
        /// </summary>
        public SubMessageType Type { get; set; }

        /// <summary>
        /// 关键标识 比如商品sku_id
        /// </summary>
        public string KeyID{ get; set; }

        /// <summary>
        /// 消息体内容 json 字符串
        /// </summary>
        public string Content{ get; set; }

        /// <summary>
        /// 请求次数，最多7次
        /// </summary>
        public long RequestCount{ get; set; }

        /// <summary>
        /// 最后请求时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastRequestTime{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime{ get; set; }

        public MessageHistory()
        {
            CreateTime=DateTime.Now;
            UpdateTime=DateTime.Now;
        }
    }
}
