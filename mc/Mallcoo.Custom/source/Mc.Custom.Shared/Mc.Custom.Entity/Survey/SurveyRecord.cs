using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Survey
{
    /// <summary>
    /// 问卷答题记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SurveyRecord : IAutoIncr<long>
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
        /// 调查编号
        /// </summary>
        public string SurveyNo { get; set; }
        /// <summary>
        /// 对应SurveyActivity的主键
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }
        /// <summary>
        /// 第三方问卷的ID
        /// </summary>
        public string SurveyId { get; set; }
        /// <summary>
        /// 问卷名称
        /// </summary>
        public string SurveyName { get; set; }
        /// <summary>
        /// 答题时间
        /// </summary>
        public DateTime SurveyTime { get; set; }
        /// <summary>
        /// 答题人ID
        /// </summary>
        public long SurveyUID { get; set; }
        /// <summary>
        /// 答题人手机号
        /// </summary>
        public string SurveyMobile { get; set; }

        /// <summary>
        /// 答题人姓名
        /// </summary>
        public string SurveyUName { get; set; }

        /// <summary>
        /// 答题人卡号
        /// </summary>
        public string SurveyCardNo { get; set; }
        ///// <summary>
        ///// 奖励状态
        ///// </summary>
        //public RewardStatus RewardStatus { get; set; }

        #region 奖励积分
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
        /// 奖励积分log
        /// </summary>
        public List<RewardLog> RewardBonusLog { get; set; }

        #endregion

        #region 奖励券
        /// <summary>
        /// 奖励券状态
        /// </summary>
        public RewardStatus RewardCouponStatus { get; set; }
        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<RewardCoupon> RewardCouponList { get; set; }
        #endregion
        #region 奖励游戏
        /// <summary>
        /// 奖励券状态
        /// </summary>
        public RewardStatus RewardGameStatus { get; set; }
        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }
        /// <summary>
        /// 奖励游戏
        /// </summary>
        public List<RewardGameItem> RewardGameList { get; set; }
        #region 奖励游戏(新)
        /// <summary>
        /// 奖励券状态
        /// </summary>
        public RewardStatus RewardGameV2Status { get; set; } = RewardStatus.NotReward;

        /// <summary>
        /// 奖励游戏机会(新)
        /// </summary>
        public bool IsRewardGameV2 { get; set; }

        /// <summary>
        /// 游戏(新)
        /// </summary>
        public List<RewardGameItem> RewardGameV2List { get; set; }
        #endregion

        #endregion
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 是否发奖励
        /// </summary>
        public bool IsSendReward { get; set; }
    }
    public class RewardCoupon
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
        public List<CouponItem> CouponList { get; set; }
        /// <summary>
        /// 这种券是否发券成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 奖励券log
        /// </summary>
        public List<RewardLog> RewardCouponLog { get; set; }
    }
    public class CouponItem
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
    }
    public class RewardGameItem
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
        /// 类型id
        /// </summary>
        public int TypeId { get; set; } = 0;
        /// <summary>
        /// 启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
        /// <summary>
        /// 这种游戏是否奖励成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 游戏地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 奖励游戏log
        /// </summary>
        public List<RewardLog> RewardGameLog { get; set; }
    }
    public class RewardLog
    {
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }
        /// <summary>
        /// 奖励名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 奖励是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrorMsg { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperaterID { get; set; }
        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OperaterName { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
