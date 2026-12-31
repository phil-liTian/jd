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
    /// 增开进件任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AddtionalOpenApplyMentTask : TaskBase, IAutoIncr<long>
    {
        /// <summary>
        /// Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 支付中心商户账号ID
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
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 申请来源
        /// </summary>
        public ApplySourceType DataSource { get; set; }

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
        /// <summary>
        /// 申请进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        public override string GetSerchKey()
        {
            return ShopAccountId.ToString();
        }
    }
}
