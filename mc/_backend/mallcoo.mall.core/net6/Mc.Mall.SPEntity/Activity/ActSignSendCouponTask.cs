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
    /// 活动报名异步发券任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActSignSendCouponTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
        /// 重试次数剩余次数
        /// </summary>
        public int RetryOverCount { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public PromotionTaskStatus Status { get; set; }
        /// <summary>
        ///  是否授权【默认未授权】
        /// </summary>
        public bool IsEmpower { get; set; }
        /// <summary>
        ///  授权值
        /// </summary>
        public string AuthApplyID { get; set; }
        /// <summary>
        /// 是否已写入hangFire 【0:未写入；1、已写入】
        /// </summary>
        public int IsWriteToHangFire { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public ActSignSendCouponTask()
        {
            Status = PromotionTaskStatus.Queue;
            CreateTime = DateTime.Now;
            IsWriteToHangFire = 0;
            IsEmpower = false;
        }
    }
}
