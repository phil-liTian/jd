using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.PPEntity
{
    [BsonIgnoreExtraElements]
    public class CheckinActivityStatistics_PP : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 签到活动ID
        /// </summary>
        public long CheckinActivityID { get; set; }

        /// <summary>
        /// 签到活动名称
        /// </summary>
        public string CheckinActivityName { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 最大签到天数
        /// </summary>
        public int MaxCheckinDays { get; set; }

        /// <summary>
        /// 活动说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 连续或累计签到天数
        /// </summary>
        public int CheckinDays { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 状态，1：正常，-1：过期
        /// </summary>
        public Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckinActivityStatistics_PP()
        {
            CreateTime = LastUpdateTime = DateTime.Now;
            Status = Enum.Status.Normal;
        }
    }
}
