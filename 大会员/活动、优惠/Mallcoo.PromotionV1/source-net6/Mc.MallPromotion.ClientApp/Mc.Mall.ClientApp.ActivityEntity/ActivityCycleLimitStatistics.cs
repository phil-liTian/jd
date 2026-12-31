using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    /// <summary>
    /// 周期活动限制统计【单日所有场次中能报名的场次以及人次】
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityCycleLimitStatistics : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }


        #region 单日所有场次中，每人最多课报名的场次与人次
        /// <summary>
        /// 日期限制值【例如：2025-09-30，值为20250930】
        /// </summary>
        public long DayStamp { get; set; }
        /// <summary>
        /// 场次日期【例如：2025-09-30，值为20250930】
        /// </summary>
        public string SessionDate { get; set; }
        /// <summary>
        /// 每日场次中最多报名的人次数量--用户已报名次数
        /// </summary>
        public int DayPersionCount { get; set; }
        /// <summary>
        /// 每日场次中最多报名的场次数量--用户已报名次数
        /// </summary>
        public int DaySessionCount { get; set; }
        /// <summary>
        /// 用户报名的场次【不去重的】
        /// </summary>
        public List<long> SessionIdList { get; set; }

        /// <summary>
        /// 查询修改描述
        /// </summary>
        public string Msg { get; set; }
        #endregion
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public ActivityCycleLimitStatistics()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }
}
