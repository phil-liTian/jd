using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 微信免密重试任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxNosecRePayTask:TaskBase,IEntity<string>
    {
        public override string GetSerchKey()
        {
            return PayOrderId;
        }
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        public string PayOrderId { get; set; }
        /// <summary>
        /// 重试间隔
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
        /// <summary>
        /// 支付渠道 
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
