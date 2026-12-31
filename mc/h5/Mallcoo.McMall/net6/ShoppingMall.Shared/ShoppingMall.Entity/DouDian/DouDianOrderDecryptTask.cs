using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Entity.DouDian
{
    /// <summary>
    /// 抖店订单解密任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DouDianOrderDecryptTask : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 消息ID（幂等）
        /// </summary>
        public string MsgID { get; set; }

        /// <summary>
        /// 请求入参
        /// </summary>
        public string RequestJson { get; set; }

        /// <summary>
        /// 请求回参
        /// </summary>
        public string ResponseJson { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public Enum.Task.TaskStatus TaskStatus { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 计划执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PlannedTime { get; set; }

        /// <summary>
        /// 记录创建时间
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
