using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 签到统计表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CheckinStatistics : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 总签到次数
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 连续签到天数
        /// </summary>
        public long ContinuousDayCount { get; set; }

        /// <summary>
        /// 本周连续签到天数
        /// </summary>
        public long WeekContinuousDayCount { get; set; }

        /// <summary>
        /// 本月连续签到天数
        /// </summary>
        public long MonthContinuousDayCount { get; set; }

        /// <summary>
        /// 最后更新日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastUpdateDate { get; set; }
        public CheckinStatistics()
        {
            TotalCount = 1;
            ContinuousDayCount = 1;
            WeekContinuousDayCount = 1;
            MonthContinuousDayCount = 1;
            LastUpdateDate = DateTime.Now.Date;
        }

    }
}
