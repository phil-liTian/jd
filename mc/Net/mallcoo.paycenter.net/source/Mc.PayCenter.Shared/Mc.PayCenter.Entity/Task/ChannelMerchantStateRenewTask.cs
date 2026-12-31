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
    /// 渠道商户状态更新任务
    /// </summary>
    public class ChannelMerchantStateRenewTask : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public ChannelMerchantRenewStatus Status { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 已经重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }
        /// <summary>
        /// 开始执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteInTime { get; set; }

        /// <summary>
        ///执行结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteEndTime { get; set; }

        /// <summary>
        /// 申请者用户ID
        /// </summary>
        public long ApplyUserId { get; set; }
        /// <summary>
        /// 申请者
        /// </summary>
        public string ApplyUserName { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        public ChannelMerchantStateRenewTask()
        {
            Status = ChannelMerchantRenewStatus.Queue;
            CreateTime = DateTime.Now;
        }
    }
}
