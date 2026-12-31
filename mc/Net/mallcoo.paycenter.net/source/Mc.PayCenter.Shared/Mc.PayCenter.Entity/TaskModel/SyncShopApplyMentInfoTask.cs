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
    [BsonIgnoreExtraElements]
    public class SyncShopApplyMentInfoTask : TaskBase, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long ShopAccountId { get; set; }

        /// <summary>
        /// 进件申请渠道
        /// </summary>
        public ApplyMentChannel Channel { get; set; }

        /// <summary>
        /// 进件单号
        /// </summary>
        public string ApplyMentOrderId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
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
            return ID.ToString();
        }

        public void IncreCount()
        {
            Interval *= 2;
            if (Interval > 3600)
                Interval = 3600;
            NextExeTime = DateTime.Now.AddSeconds(Interval);
            RetryCount++;
        }
        public SyncShopApplyMentInfoTask()
        {

        }

        public SyncShopApplyMentInfoTask(long accountId, ApplyMentChannel channel)
        {
            Interval = 15;
            CreateTime = DateTime.Now;
            NextExeTime = DateTime.Now.AddSeconds(10);
            ShopAccountId = accountId;
            Channel = channel;
            RetryCount = 0;
        }
    }
}