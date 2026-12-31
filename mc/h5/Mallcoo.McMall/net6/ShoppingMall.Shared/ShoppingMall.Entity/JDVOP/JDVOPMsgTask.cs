using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.JDVOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.JDVOP
{
    /// <summary>
    /// VOP消息实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDVOPMsgTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 消息ID
        /// </summary>
        public string MsgID { get; set; }

        /// <summary>
        /// VOP更新时间
        /// </summary>
        public string VOPUpdated { get; set; }

        /// <summary>
        /// VOP创建时间
        /// </summary>
        public string VOPCreated { get; set; }

        /// <summary>
        /// 是否有效消息
        /// </summary>
        public int Yn { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public JDVOPMsgType Type { get; set; }

        /// <summary>
        /// 客户ID
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 消息正文
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否成功（true：成功）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 是否锁定（true：已锁定）
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 锁定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
