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
    /// 活动通知时间调整
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActivityNotice : IAutoIncr<long>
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

        #region 第一次修改前数据  如果最后一次修改与第一次修改前是一样的，则不需要执行任务
        /// <summary>
        /// 消息推送类型【0、按活动开始前多少小时；1、按活动开始前多少天】
        /// </summary>
        public int FirstSendTimeType { get; set; } = 0;
        /// <summary>
        /// 提前多少天
        /// </summary>
        public int FirstPreDays { get; set; } = 0;
        /// <summary>
        /// 什么时间推送
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? FirstPreTime { get; set; }
        /// <summary>
        /// 提前多少小时推送【默认24小时】
        /// </summary>
        public int FirstPreHours { get; set; } = 24;
        #endregion

        #region 最后一次修改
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PreTime { get; set; }
        /// <summary>
        /// 提前多少小时推送【默认24小时】
        /// </summary>
        public int PreHours { get; set; } = 24;
        #endregion

        /// <summary>
        /// 原因
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 执行状态【1、待执行；2、执行中；3、成功；4、失败；5、无需执行；】
        /// </summary>
        public int ExecuteStatus { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExecuteTime { get; set; }
        /// <summary>
        /// 执行天数【19700101-至今】
        /// </summary>
        public long ExecuteTimeDay { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 无参构造
        /// </summary>
        public ActivityNotice()
        {
            CreateTime = DateTime.Now;
            ExecuteStatus = 1;
            // 任务时第二天执行，所以新增时计算当天天数再+1
            ExecuteTimeDay = Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays) + 1);
        }
    }
}
