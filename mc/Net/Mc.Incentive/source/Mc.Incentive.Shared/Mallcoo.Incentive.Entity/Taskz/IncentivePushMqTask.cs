using Mc.Incentive.Enum.Other;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Taskz
{
    /// <summary>
    /// 满赠推送队列任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentivePushMqTask : IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID（IncentiveOrder.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 满赠变更类别
        /// </summary>
        public IncentiveChangeType IncentiveChange { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 传入参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 执行描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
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
