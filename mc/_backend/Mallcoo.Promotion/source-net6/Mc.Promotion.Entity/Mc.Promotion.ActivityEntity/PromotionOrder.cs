using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.ActivityEntity
{
    /// <summary>
    /// 订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionOrder : Mc.Mall.Entity.PromotionOrder
    {
        /// <summary>
        /// 场次日期--2025-12-23 存储为20251223
        /// </summary>
        public int SessionDay { get; set; }

        /// <summary>
        /// 活动场次开始时间（精确到分钟），供报名记录列表过滤和排序。
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivitySessionStartTime { get; set; }

        /// <summary>取场次日期及其开始时分；没有有效场次日期时使用原始开始时间。</summary>
        public static DateTime GetActivitySessionStartTime(DateTime startTime, int sessionDay = 0)
        {
            if (sessionDay >= 19000101 && DateTime.TryParseExact(sessionDay.ToString(), "yyyyMMdd",
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var day))
            {
                startTime = day.Date.AddHours(startTime.Hour).AddMinutes(startTime.Minute);
            }
            return startTime.AddTicks(-(startTime.Ticks % TimeSpan.TicksPerMinute));
        }
    }
}
