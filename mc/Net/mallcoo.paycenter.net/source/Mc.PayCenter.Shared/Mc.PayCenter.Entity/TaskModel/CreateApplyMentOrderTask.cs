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
    [BsonIgnoreExtraElements]
    public class CreateApplyMentOrderTask : TaskBase, IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 申请ID
        /// </summary>
        public long ApplyMentId { get; set; }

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
        /// 进件申请渠道
        /// </summary>
        public ApplyMentChannel Channel { get; set; }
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
    }
}
