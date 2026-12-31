using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.McProduct
{
    /// <summary>
    /// 第三方消息任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class third_msg_task : IEntity<string>
    {
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }


        /// <summary>
        /// 渠道类型
        /// </summary>
        [BsonElement("scm_type")]
        public int ScmType { get; set; }

        /// <summary>
        /// 消息ID
        /// </summary>
        [BsonElement("msg_id")]
        public string MsgId { get; set; }


        /// <summary>
        /// 是否有效消息
        /// </summary>
        [BsonElement("yn")]

        public int Yn { get; set; }

        /// <summary>
        ///  消息类型 ThirdMessageType
        /// </summary>
        [BsonElement("type")]
        public int Type { get; set; }

        /// <summary>
        /// 客户ID
        /// </summary>
        [BsonElement("client_id")]
        public string ClientId { get; set; }

        /// <summary>
        /// 消息正文
        /// </summary>
        [BsonElement("content")]
        public string Content { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonElement("execute_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        [BsonElement("execute_count")]
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [BsonElement("execute_status")]
        public int ExecuteStatus { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        [BsonElement("message")]
        public string Message { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonElement("create_time")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public third_msg_task()
        {
            ScmType = 10;
            ExecuteStatus = 1;
            ExecuteTime = DateTime.Now;
            CreateTime = DateTime.Now;
        }
    }
}
