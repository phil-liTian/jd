using Mc.Custom.Enum.JMJT;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.SYGJ
{
    /// <summary>
    /// 
    /// </summary>
    public class SYGJActivity : LBaseMPEntity
    {
        /// <summary>
        /// 活动编号
        /// </summary>
        public string ActivityNo { get; set; }
        /// <summary>
        /// 主图
        /// </summary>
        public string MainImg { get; set; }
        /// <summary>
        /// 活动标题
        /// </summary>
        public string Titile { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Begin { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime End { get; set; }
        /// <summary>
        /// 活动说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 活动阶段（未开始/进行中/已结束【根据周期自动计算】）
        /// </summary>
        [BsonIgnore]
        public ActivityStatus status
        {
            get
            {
                DateTime now = DateTime.Now;
                if (now < Begin)
                {
                    return ActivityStatus.未开始;
                }
                if (now >= Begin && now < End)
                {
                    return ActivityStatus.进行中;
                }
                if (now >= End)
                {
                    return ActivityStatus.已结束;
                }
                return ActivityStatus.None;
            }
        }
        /// <summary>
        /// 领取名额
        /// </summary>
        public int Quota { get; set; }
        /// <summary>
        /// 剩余名额
        /// </summary>
        public int RemainingPlaces { get; set; }
    }
}
