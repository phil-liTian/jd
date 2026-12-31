using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Entity.JDCPT
{
    /// <summary>
    /// 京东开普勒店铺退货地址任务表
    /// 目前用于自动创建的开普勒售后单的退货地址补全（抖店有该逻辑）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDCPTReturnAddressTask : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 猫酷订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 猫酷退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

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
