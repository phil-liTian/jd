using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 招行签约用户推送任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CmbUserSyncTask : TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// key
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 下次通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextNotifyTime { get; set; }
        /// <summary>
        /// 通知状态
        /// </summary>
        public NotifyState State { get; set; }

        /// <summary>
        /// 下次基础间隔秒数
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSerchKey()
        {
            return UserId.ToString();
        }
    }
}
