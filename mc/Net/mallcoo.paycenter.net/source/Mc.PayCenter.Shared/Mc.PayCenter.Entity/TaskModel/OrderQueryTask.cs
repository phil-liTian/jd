using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class OrderQueryTask: TaskBase, IEntity<String>
    {
        /// <summary>
        /// 主键,（支付单号_支付渠道_支付账号版本）
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 支付渠道 
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState OrderState { get; set; }
        /// <summary>
        /// 支付账号版本
        /// </summary>
        public int AccountVersion { get; set; }
        /// <summary>
        /// 执行间隔（秒）
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get;set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StopExecTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 账号AppId
        /// </summary>
        public string AppId { get; set; }

        public override string GetSerchKey()
        {
            return OrderId;
        }
    }

    
}
