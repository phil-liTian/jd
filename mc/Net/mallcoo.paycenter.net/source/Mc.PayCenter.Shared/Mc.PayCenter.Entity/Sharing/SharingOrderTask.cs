using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace Mc.PayCenter.Entity.Sharing
{
    /// <summary>
    /// 分账任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingOrderTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 分账订单号
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 分账订单号
        /// </summary>
        public string SharingOrderId { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PaymentOrderId { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        public DateTime NextExeTime { get; set; }

        public int Channel { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }

        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
