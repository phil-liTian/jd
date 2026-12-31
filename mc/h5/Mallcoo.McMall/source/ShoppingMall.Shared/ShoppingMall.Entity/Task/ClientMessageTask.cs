using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Task
{
    /// <summary>
    /// C端及时消息推送任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ClientMessageTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 消息类型
        /// </summary>
        public ClientMessageType ClientMessageType { get; set; }
        /// <summary>
        /// 消息任务必要数据
        /// </summary>
        public string JsonStr{ get; set; }

        /// <summary>
        /// 返回结果信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }
        
        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ClientMessageTask() {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
