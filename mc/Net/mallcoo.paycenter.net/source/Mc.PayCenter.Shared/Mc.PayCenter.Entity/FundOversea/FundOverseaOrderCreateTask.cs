using Mc.PayCenter.Entity.TaskModel;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.FundOversea
{
    /// <summary>
    /// 创建资金出境单任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaOrderCreateTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 订单id
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int Interval { get; set; }

        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
