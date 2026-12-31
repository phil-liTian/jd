using Mc.Incentive.Enum.Taskz;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Incentive.Entity.Taskz
{
    /// <summary>
    /// 奖励全部发放成功发消息通知用户任务
    /// </summary>

    [BsonIgnoreExtraElements]
    public class AwardSuccessMsgTask : IEntity<string>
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
        /// 奖励发放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AwardSendTime { get; set; }

        /// <summary>
        /// 任务执行状态
        /// </summary>
        public TaskStatusEnum TaskStatus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 入参
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 回参
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 任务执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecTime { get; set; }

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
