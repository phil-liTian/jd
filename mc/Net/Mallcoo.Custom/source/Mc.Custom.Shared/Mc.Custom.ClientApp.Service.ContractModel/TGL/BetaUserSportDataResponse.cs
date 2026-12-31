using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 贝塔用户运动数据信息
    /// </summary>
    public class BetaUserSportDataResponse
    {
        /// <summary>
        /// 用户信息
        /// </summary>
        public UserInfo UserInfo { get; set; }

        /// <summary>
        /// 当日运动数据
        /// </summary>
        public SportDayData SportDayData { get; set; }

        /// <summary>
        /// 排行信息
        /// </summary>
        public RankInfo RankInfo { get; set; }

        /// <summary>
        /// 奖励信息
        /// </summary>
        public RewardInfo RewardInfo { get; set; }


        /// <summary>
        /// 用户历史数据
        /// </summary>
        public List<SportHistory> SportHistory { get; set; }

        /// <summary>
        /// 周运动信息
        /// </summary>
        public List<SportWeekData> SportWeekData { get; set; }
    }
    /// <summary>
    /// 用户信息
    /// </summary>
    public class UserInfo
    {

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 当前用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别  1:男  2:女
        /// </summary>
        public int Gender { get; set; }

        /// <summary>
        /// 身高 厘米
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 体重 千克
        /// </summary>
        public int Weight { get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// 是否已完善信息
        /// </summary>
        public bool IsPerfect { get; set; }

        /// <summary>
        /// 是否隐藏用户信息
        /// </summary>
        public bool IsHide { get; set; }
    }

    /// <summary>
    /// 当日运动数据
    /// </summary>
    public class SportDayData
    {
        /// <summary>
        /// 当日运动总距离（单位：米 ）
        /// </summary>
        public int Distance { get; set; }

        /// <summary>
        /// 当日运动总时长（单位：秒）
        /// </summary>
        public int SportTime { get; set; }


        /// <summary>
        /// 当日平均配速（单位：秒 ）
        /// </summary>
        public int AveragePace { get; set; }

        /// <summary>
        /// 当日总能量消耗 （单位：千卡）
        /// </summary>
        public double Energy { get; set; }


    }
    /// <summary>
    /// 用户排行信息
    /// </summary>
    public class RankInfo
    {
        /// <summary>
        /// sumPeople Integer 总共人数
        /// </summary>
        public int SumPeople { get; set; }

        /// <summary>
        ///  ranking Integer 公园排行
        /// </summary>
        public string Ranking { get; set; }
    }

    /// <summary>
    /// 奖励信息
    /// </summary>
    public class RewardInfo
    {
        /// <summary>
        /// 历史运动总距离（单位：米 ）
        /// </summary>
        public int TotalDistance { get; set; }

        /// <summary>
        /// 历史总能量消耗 （单位：千卡）
        /// </summary>
        public double TotalEnergy { get; set; }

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
    #region 分段奖励规则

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
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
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

        ///// <summary>
        ///// 库存
        ///// </summary>
        //public int StoreCount { get; set; }

        ///// <summary>
        ///// 可用
        ///// </summary>
        //public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        ///// <summary>
        ///// 发放方
        ///// </summary>
        //public string MallOrShopName { get; set; }

        ///// <summary>
        ///// 是否支持口令验证
        ///// </summary>
        //public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }

        ///// <summary>
        ///// 有效期
        ///// </summary>
        //public string YXQ { get; set; }

    }

    /// <summary>
    /// 阶段奖励规则
    /// </summary>
    public class SportRewardRuleModel
    {
        /// <summary>
        /// 是否已奖励
        /// </summary>
        public bool IsReward { get; set; }

        /// <summary>
        /// 奖励规则编号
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

    #endregion 分段奖励规则





    /// <summary>
    /// 用户历史数据
    /// </summary>
    public class SportHistory
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string SportDateStr { get; set; }

        /// <summary>
        /// 运动日期（运动数据产生的日期时间）
        /// </summary>
        public DateTime SportsDate { get; set; }

        /// <summary>
        /// 当日运动总距离（单位：米 ）
        /// </summary>
        public int Distance { get; set; }

        /// <summary>
        /// 当日总能量消耗 （单位：千卡）
        /// </summary>
        public double Energy { get; set; }
    }


    /// <summary>
    /// 周运动信息
    /// </summary>
    public class SportWeekData
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string SportDate { get; set; }

        /// <summary>
        /// 周几
        /// </summary>
        public List<int> DayList { get; set; }

        /// <summary>
        /// 一年中的第几周
        /// </summary>
        public int WeekOfYear { get; set; }

        /// <summary>
        /// 运动标签（周运动统计）
        /// </summary>
        public string MotionLabel { get; set; }

    }


    #region Rank Model

    public class RankResponse
    {
        public int code { get; set; }
        public string message { get; set; }
        public RankModel data { get; set; }
    }
    public class RankModel
    {
        public string username { get; set; }
        public string img { get; set; }
        public double totalDistance { get; set; }
        public RankData week { get; set; }
        public RankData month { get; set; }
        public RankData today { get; set; }
        public int countryNo { get; set; }
        public int parkNo { get; set; }
        public string parkName { get; set; }
        public string parkImage { get; set; }
    }

    public class RankData
    {
        /// <summary>
        ///         distance Integer 距离 单位：米
        /// </summary>
        public double distance { get; set; }
        /// <summary>
        /// sportTime Integer 时间 单位：秒
        /// </summary>
        public int sportTime { get; set; }
        /// <summary>
        ///          Double 消耗热量 单位：kcal
        /// </summary>
        public double energy { get; set; }
        /// <summary>
        /// sumPeople Integer 总共人数
        /// </summary>
        public int sumPeople { get; set; }

        /// <summary>
        ///  ranking Integer 公园排行
        /// </summary>
        public string ranking { get; set; }
        /// <summary>
        /// ratio Double 超过里程比例
        /// </summary>

        public string ratio { get; set; }

        /// <summary>
        /// speed Integer 平均配速 平均值值
        /// </summary>
        public string speed { get; set; }

        /// <summary>
        ///  minkm String 平均配速展示值 列如 15'00"
        /// </summary>
        public string minkm { get; set; }


    }
    #endregion Rank Model

}
