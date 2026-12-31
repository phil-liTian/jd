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
    /// 活动订阅消息提醒历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActivityRemindHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 提醒ID
        /// </summary>
        public long RemindID { get; set; }
        /// <summary>
        /// 是否及时【true:是；false:否】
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
        /// 推送人
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 预计推送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EstimateTime { get; set; }
        /// <summary>
        /// 推送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }
        /// <summary>
        /// 重试次数（默认3次）
        /// </summary>
        public int TryCount { get; set; }
        /// <summary>
        /// 重试次数剩余次数
        /// </summary>
        public int RetryOverCount { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 无参构造
        /// </summary>
        public ActivityRemindHistory()
        {
            CreateTime = DateTime.Now;
        }
    }
}
