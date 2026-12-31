using Mc.Incentive.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Other
{
    /// <summary>
    /// 发放赠品错误的待处理订单任务实体
    /// </summary>
    [Obsolete]
    [BsonIgnoreExtraElements]
    public class OrderGiftFailTask : IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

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
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态（删除 | -1    表示此任务执行成功）
        /// </summary>
        public StateType State { get; set; }

        public OrderGiftFailTask()
        {
            ExecuteCount = 0;
            CreateTime = DateTime.Now;
            State = StateType.Normal;
        }
    }
}
