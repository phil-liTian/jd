using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 提交进件工单任务
    /// </summary>
    public class SubmitApplyMentOrderTask : TaskBase, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商户账号Id
        /// </summary>
        public long ShopAccountId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplyUserId { get; set; }

        /// <summary>
        /// 申请人姓名
        /// </summary>
        public string ApplyUserName { get; set; }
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
        /// <summary>
        /// 渠道,已经废弃，请使用ApplyChannel，后期干掉
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 申请来源
        /// </summary>
        public ApplySourceType DataSource { get; set; }

        /// <summary>
        /// 进件申请渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSerchKey()
        {
            return ShopAccountId.ToString();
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
