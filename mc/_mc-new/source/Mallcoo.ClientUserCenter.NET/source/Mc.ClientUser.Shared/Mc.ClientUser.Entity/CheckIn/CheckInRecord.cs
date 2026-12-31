using Mc.Mall.Enum;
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
    /// 签到记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CheckInRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 签到ID
        /// </summary>
        public long CheckInID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 签到时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CheckinTime { get; set; }

        /// <summary>
        /// 连续签到天数
        /// </summary>
        public long ContinuousDayCount { get; set; }

        /// <summary>
        /// 领取奖励状态(1-已领取，2-未领取，3-空)
        /// </summary>
        public int GetStatus { get; set; }
        /// <summary>
        /// 发放状态（1：发放成功，2：发放失败,3-空）
        /// </summary>
        public int GiveStatus { get; set; }
        /// <summary>
        /// 发放失败原因
        /// </summary>
        public string GiveFailMsg { get; set; }

        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType? RewardType { get; set; }


        #region 券奖励
        /// <summary>
        /// 券ID
        /// </summary>
        public long? CardVoucherID { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponRewardTitle { get; set; }
        /// <summary>
        /// 券张数
        /// </summary>
        public string CouponCount { get; set; }
        #endregion
        #region 积分奖励
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public double? Points { get; set; }
        #endregion
        #region 抽奖奖励
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long LotteryID { get; set; }
        /// <summary>
        /// 奖励次数
        /// </summary>
        public int LotteryCount { get; set; }
        /// <summary>
        /// 抽奖名称
        /// </summary>
        public string LotteryName { get; set; }
        #endregion

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckInRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            GiveStatus = 3;
            GetStatus = 3;
        }
    }
}
