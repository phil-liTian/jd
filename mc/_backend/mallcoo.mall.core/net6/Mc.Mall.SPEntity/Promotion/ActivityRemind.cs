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
    /// 活动订阅消息提醒
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActivityRemind : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 是否及时推送【true:是；false:否】
        /// </summary>
        public bool IsTimely { get; set; }
        /// <summary>
        /// 提醒类型【1、报名开始提醒；2、活动开始提醒；3、报名成功提醒；4、报名失败提醒；】
        /// </summary>
        public int RemindType { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 推送人
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 预计推送时间[报名提醒、活动开始提醒]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EstimateTime { get; set; }
        /// <summary>
        /// 推送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SendTime { get; set; }
        /// <summary>
        /// 成功报名总次数【活动开始提醒使用】
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 成功报名剩余次数【活动开始提醒使用】
        /// </summary>
        public int RemindCount { get; set; }
        /// <summary>
        /// 重试次数（默认3次）
        /// </summary>
        public int TryCount { get; set; }
        /// <summary>
        /// 重试次数剩余次数
        /// </summary>
        public int RetryOverCount { get; set; }
        /// <summary>
        /// 执行状态
        /// </summary>
        public PromotionTaskStatus Status { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 是否执行完成[如果活动开始提醒剩余成功次数为0了直接改为执行完成]
        /// </summary>
        public bool IsExcuteComplete { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 授权ID
        /// </summary>
        public string AuthApplyID { get; set; }
        /// <summary>
        /// 当前报名时间
        /// </summary>
        public string SignTime { get; set; }
        /// <summary>
        /// 消息推送类型【0、按活动开始前多少小时；1、按活动开始前多少天】
        /// </summary>
        public int SendTimeType { get; set; } = 0;
        /// <summary>
        /// 提前多少天
        /// </summary>
        public int PreDays { get; set; } = 0;
        /// <summary>
        /// 什么时间推送
        /// </summary>
        public string PreTime { get; set; }
        /// <summary>
        /// 提前多少小时推送【默认24小时】
        /// </summary>
        public int PreHours { get; set; } = 24;

        /// <summary>
        /// 无参构造
        /// </summary>
        public ActivityRemind()
        {
            CreateTime = DateTime.Now;
            Status = PromotionTaskStatus.Queue;
            TryCount = 3;
            RetryOverCount = 3;
            IsExcuteComplete = false;
            TotalCount = 0;
            RemindCount = 0;
        }
    }
}
