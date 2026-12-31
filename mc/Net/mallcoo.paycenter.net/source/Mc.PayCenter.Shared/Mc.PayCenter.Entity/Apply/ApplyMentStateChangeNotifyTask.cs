using Mc.PayCenter.Entity.TaskModel;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 进件状态变更通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ApplyMentStateChangeNotifyTask : TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心商户账号ID
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 执行间隔（秒）
        /// </summary>
        public int Interval { get; set; }


        public override string GetSerchKey()
        {
            return MchId.ToString();
        }

        public void IncreCount()
        {
            Interval *= 2;
            if (Interval > 3600)
                Interval = 3600;
            NextExeTime = DateTime.Now.AddSeconds(Interval);
            RetryCount++;
        }
    }
}
