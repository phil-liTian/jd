using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class SendRewardResponse : ResponseModel<SendRewardModel>
    {
    }

    public class SendRewardModel
    {
        /// <summary>
        /// 奖励状态
        /// 1全部成功
        /// 2.部分成功
        /// 3.都不成功
        /// </summary>
        public long  RewardStatus { get; set; }
        /// <summary>
        /// 奖励积分是否发放成功
        /// </summary>
        public bool IsRewardBonusSuccess { get; set; }
        /// <summary>
        ///  是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }
        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }
        /// <summary>
        /// 奖励券状态
        /// </summary>
        public Enum.RewardStatus RewardCouponStatus { get; set; }
        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }
        /// <summary>
        /// 奖励券
        /// </summary>
        public List<RewardCouponDtoItem> RewardCouponList { get; set; }
        /// <summary>
        /// 奖励券状态
        /// </summary>
        public Enum.RewardStatus RewardGameStatus { get; set; }
        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }
        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public List<RewardGameDtoItem> RewardGameList { get; set; }
        #region 奖励游戏(新)
        /// <summary>
        /// 奖励券状态
        /// </summary>
        public Enum.RewardStatus RewardGameV2Status { get; set; } = Enum.RewardStatus.NotReward;

        /// <summary>
        /// 奖励游戏机会(新)
        /// </summary>
        public bool IsRewardGameV2 { get; set; }

        /// <summary>
        /// 游戏(新)
        /// </summary>
        public List<RewardGameDtoItem> RewardGameV2List { get; set; }
        #endregion
    }
    public class RewardCouponDtoItem
    {
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 券
        /// </summary>
        public List<long> CouponList { get; set; }
        /// <summary>
        /// 这种券是否发券成功
        /// </summary>
        public bool IsSuccess { get; set; }

    }
    public class RewardGameDtoItem
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 这种游戏是否奖励成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 类型id
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// 游戏地址
        /// </summary>
        public string Url { get; set; }
    }
}
