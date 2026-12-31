using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    public class InviteRewardResponse : ResponseModel<InviteRewardModel>
    {
    }
    public class InviteRewardModel
    {
        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }

        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<RewardedCoupon> RewardCouponList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 奖励游戏
        /// </summary>
        public List<RewardedGame> RewardGameList { get; set; }
    }

    public class RewardedGame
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
        /// 启用时间
        /// </summary>
        public string EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpiredTime { get; set; }
    }

    public class RewardedCoupon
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
        public List<Coupon> CouponList { get; set; }
    }
    public class Coupon
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public string EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpiredTime { get; set; }
    }
}
