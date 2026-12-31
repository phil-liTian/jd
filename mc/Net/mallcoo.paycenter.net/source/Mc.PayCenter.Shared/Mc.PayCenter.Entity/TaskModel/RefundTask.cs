using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 退款处理任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RefundTask: TaskBase, IEntity<String>
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        public DateTime NextExeTime { get; set; }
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
