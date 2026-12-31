using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 签到
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupCheckin : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团id
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 签到时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CheckinTime { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }
        /// <summary>
        /// 唯一索引
        /// </summary>
        public string UniqueIndex { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupCheckin()
        {
            CheckinTime = DateTime.Now;
            var minValue = new DateTime(1970, 1, 1);
            MillisecondsTime = Convert.ToInt64(Math.Floor((CheckinTime.Date - minValue).TotalMilliseconds));
        }
    }
}
