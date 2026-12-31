using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class OrderCreateTask : TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// 主键,（支付单号_支付渠道_支付账号版本）
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 创建订单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateOrderTime { get; set; }

        /// <summary>
        /// 订单过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderExpireTime { get; set; }

        /// <summary>
        /// 执行间隔（秒）
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        public override string GetSerchKey()
        {
            return OrderId;
        }
    }
}
