using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动退款单任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActivityRefundTask : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 任务编号【用于退款回调查找数据】
        /// </summary>
        public string TaskNo { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 报名记录ID
        /// </summary>
        public long SignID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 是否过期退(true:过期退)
        /// </summary>
        public bool IsExpire { get; set; }

        /// <summary>
        /// 重试次数（默认3次）
        /// </summary>
        public int TryCount { get; set; }

        /// <summary>
        /// 重试次数剩余次数
        /// </summary>
        public int RetryOverCount { get; set; }

        /// <summary>
        /// 动作【需要做哪些操作】
        /// </summary>
        public ActionType ActionType { get; set; }

        /// <summary>
        /// 动作描述
        /// </summary>
        public string ActionTypeDesc { get; set; }

        /// <summary>
        /// 订单关联编号
        /// </summary>
        public string RefundTaskNo { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public PromotionTaskStatus Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 是否授权[默认未授权]
        /// </summary>
        public bool IsEmpower { get; set; } = false;
        /// <summary>
        /// 构造函数
        /// </summary>
        public ActivityRefundTask()
        {
            TryCount = 3;
            CreateTime = DateTime.Now;
            Status = PromotionTaskStatus.Queue;
            IsEmpower = false;
        }

    }
}
