using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Entity.Task
{
    /// <summary>
    /// 第三方异步交互退单任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdPartyAfsOrderTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 第三方来源
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 执行次数（用于第三方接口重复调用）
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Enum.Task.TaskStatus TaskStatus { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
