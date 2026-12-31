using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL.SportData
{
    /// <summary>
    /// 跑步奖励配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TGLSportConfig : LBaseMPEntity
    {
        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public OnLineStatus Status { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 奖励说明
        /// </summary>
        public string RewardNote { get; set; }

        #region 分段奖励规则
        /// <summary>
        /// 分段奖励规则
        /// </summary>
        public List<SportRewardRuleModel> SportRewardRuleList { get; set; }
        #endregion

    }

    public class RewardGame
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效期-开始
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EEndTime { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券编码
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }
        /// <summary>
        /// 更新券数量
        /// 添加为正数
        /// 减少为负数
        /// </summary>
        [BsonIgnore]
        public int? UpdatePutInCount { get; set; } = 0;

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }

    }

    /// <summary>
    /// 邀请阶段奖励规则
    /// </summary>
    public class SportRewardRuleModel
    {
        /// <summary>
        /// 阶梯邀请奖励规则编号
        /// </summary>
        public string SportRewardRuleNo { get; set; }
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
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }

        /// <summary>
        /// 累计里程（公里）
        /// </summary>
        public int SportDistance { get; set; }

        ///// <summary>
        ///// 奖励上限
        ///// </summary>
        //public int RewardUpperLimit { get; set; }

        ///// <summary>
        ///// 状态
        ///// </summary>
        //public InviteStatus Status { get; set; }

    }

    /// <summary>
    /// 规则比较器
    /// </summary>
    public class InviteRewardRuleComparer : IEqualityComparer<SportRewardRuleModel>
    {
        public bool Equals(SportRewardRuleModel x, SportRewardRuleModel y)
        {
            return x.SportRewardRuleNo == y.SportRewardRuleNo;
        }

        public int GetHashCode(SportRewardRuleModel obj)
        {
            return 0;
        }
    }
    /// <summary>
    /// 券比较器
    /// </summary>
    public class PutInCouponComparer : IEqualityComparer<PutInCoupon>
    {
        public bool Equals(PutInCoupon x, PutInCoupon y)
        {
            return x.PutID == y.PutID;
        }

        public int GetHashCode(PutInCoupon obj)
        {
            return 0;
        }
    }
}
