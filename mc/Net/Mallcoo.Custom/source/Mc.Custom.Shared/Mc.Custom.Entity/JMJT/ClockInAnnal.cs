using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.JMJT
{
    /// <summary>
    /// 打卡记录
    /// </summary>
    public class ClockInAnnal : LBaseMPEntity
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ClockInActivityId { get; set; }
        /// <summary>
        /// 打卡会员id
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 打卡会员手机号
        /// </summary>
        public string userPhone { get; set; }
        /// <summary>
        /// 打卡会员卡号
        /// </summary>
        public string userCardNo { get; set; }
        /// <summary>
        /// 打卡会员名
        /// </summary>
        public string userName { get; set; }
        /// <summary>
        /// 奖励下发时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RewardTime { get; set; }
        /// <summary>
        /// 打卡进度百分比
        /// </summary>
        public double Percentage { get; set; }
        /// <summary>
        /// 打卡会员选择的奖励
        /// 1[积分]2[券]3[抽奖机会]
        /// 默认为0 未选择
        /// </summary>
        public int RewardType { get; set; }
        /// <summary>
        /// 打卡会员选择的奖励
        /// 积分、券、抽奖机会
        /// </summary>
        [BsonIgnore]
        public string TRewardType
        {
            get
            {
                switch (RewardType)
                {
                    case 1:
                        return "积分";
                    case 2:
                        return "券";
                    case 3:
                        return "抽奖机会";
                    default:
                        return "";
                }
            }
        }
        /// <summary>
        /// 奖励下发状态
        /// 1未下发、2下发完成
        /// </summary>
        public int RewardStatus { get; set; }
        /// <summary>
        /// 奖励下发状态
        /// </summary>
        [BsonIgnore]
        public string TRewardStatus
        {
            get
            {
                switch (RewardStatus)
                {
                    case 1:
                        return "未下发";
                    case 2:
                        return "下发完成";
                    default:
                        return "未下发";
                }
            }
        }
        /// <summary>
        /// 打卡点集合
        /// </summary>
        public List<ClockIn> ClockIns { get; set; } = new List<ClockIn>();
        /// <summary>
        /// 奖励名称
        /// </summary>
        public string RewardName { get; set; }
    }

    /// <summary>
    /// 打卡信息
    /// </summary>
    public class ClockIn
    {
        /// <summary>
        /// 打卡时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ClockInTime { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        [BsonIgnore]
        public string TClockInTime { get { return ClockInTime.ToString("yyyy-MM-dd HH:mm:ss"); } }
        /// <summary>
        /// 打卡点名称
        /// </summary>
        public string ClockInPalceName { get; set; }
    }

}
