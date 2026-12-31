#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 签到活动
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CheckinActivity : IAutoIncr<long>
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
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否开启签到开关(开启:true; 关闭:false;)
        /// </summary>
        public bool IsOpenCheckin { get; set; }
        /// <summary>
        /// 是否开启集团签到限制(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForGroup { get; set; }

        /// <summary>
        /// 集团签到限制提醒文案：（5-30个汉字）
        /// </summary>
        public string GroupTips { get; set; }
        /// <summary>
        /// 是否开启循环签到(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenLoop { get; set; }

        /// <summary>
        /// 是否开启商场定位限制(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForPosition { get; set; }

        /// <summary>
        /// 用户距离商场地图坐标范围（单位：km，1位小数，默认5km）
        /// </summary>
        public double PositionAreaLimit { get; set; } = 5;

        /// <summary>
        /// 是否开启加企微签到(开启:true; 关闭:false; 默认false)
        /// </summary>
        public bool IsOpenCheckinForWecom { get; set; }

        /// <summary>
        /// 加企微签到配置
        /// </summary>
        public WecomConfigInfo WecomConfigInfo { get; set; } = new WecomConfigInfo();

        /// <summary>
        /// 生效日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EffectTime { get; set; }
        /// <summary>
        /// 生效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EffectEndTime { get; set; }
        /// <summary>
        /// 每日奖励计划集合
        /// </summary>
        public List<RewardPlan> RewardPlanList { get; set; }

        /// <summary>
        /// 连续签到每日奖励计划集合
        /// </summary>
        public List<RewardPlan> ContinuityRewardPlanList { get; set; } = new List<RewardPlan>();
        
        /// <summary>
        /// 累计签到每日奖励计划集合
        /// </summary>
        public List<RewardPlan> CumulativeRewardPlanList { get; set; } = new List<RewardPlan>();

        /// <summary>
        /// 是否开启会员卡限制
        /// </summary>
        public bool IsOpenMemberCard { get; set; }
        /// <summary>
        /// 会员卡样集合
        /// </summary>
        public List<MemberCardTypeObj> MemberCardList { get; set; }
        /// <summary>
        /// 付费会员等级集合
        /// </summary>
        public List<MemberCardTypeObj> MemberProCardLevelList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public CheckInActivityStatus CheckInActivityStatus { get; set; }
        
        /// <summary>
        /// 签到奖励规则
        /// </summary>
        public CheckinRewardRuleType CheckinRewardRuleType { get; set; }

        /// <summary>
        ///记录创建时间（领取时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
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
        public CheckinActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            //Status = Status.Normal;
            CheckInActivityStatus = CheckInActivityStatus.Normal;
            RewardPlanList = new List<RewardPlan>();
            EffectTime = DateTime.Now;
        }

        /// <summary>
        /// 中文天数
        /// </summary>
        public string[] ChineseDays
        {
            get
            {
                return new[]{"一","二","三","四","五","六","七","八","九","十",
                    "十一","十二","十三","十四","十五","十六","十七","十八","十九","二十",
                "二十一","二十二","二十三","二十四","二十五","二十六","二十七","二十八","二十九","三十",
                "三十一","三十二","三十三","三十四","三十五","三十六","三十七","三十八","三十九","四十",
                "四十一","四十二","四十三","四十四","四十五","四十六","四十七","四十八","四十九","五十",
                "五十一","五十二","五十三","五十四","五十五","五十六","五十七","五十八","五十九","六十",
                "六十一","六十二","六十三","六十四","六十五","六十六","六十七","六十八","六十九","七十",
                "七十一","七十二","七十三","七十四","七十五","七十六","七十七","七十八","七十九","八十",
                "八十一","八十二","八十三","八十四","八十五","八十六","八十七","八十八","八十九","九十",
                "九十一","九十二","九十三","九十四","九十五","九十六","九十七","九十八","九十九","一百"};
            }
        }
        /// <summary>
        /// 签到规则描述
        /// </summary>
        public string CheckinRuleDescribe { get; set; }


    }

    /// <summary>
    /// 会员卡类型对象
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberCardTypeObj
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 奖励计划
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RewardPlan
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 起始日期
        /// </summary>
        public int StartDay { get; set; }
        /// <summary>
        /// 截止日期
        /// </summary>

        public int EndDay { get; set; }

        #region 券奖励
        /// <summary>
        /// 券ID
        /// </summary>
        public long CardVoucherID { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponRewardTitle { get; set; }
        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CardVoucherTypeID { get; set; }
        /// <summary>
        /// 券种类名称、抽奖机会类型名称
        /// </summary>
        public string CardVoucherTypeName { get; set; }
        /// <summary>
        /// 投放量
        /// </summary>
        public long UseNumber { get; set; }

        /// <summary>
        /// 每日上限
        /// </summary>
        public long PerDayLimite { get; set; }
        /// <summary>
        /// 每日剩余上限
        /// </summary>
        public long BalancePerDayLimite { get; set; }
        /// <summary>
        /// 每人至多领取
        /// </summary>
        public long PerLimit { get; set; }
        /// <summary>
        /// 卡券系统投放量ID
        /// </summary>
        public long RefID { get; set; }
        #endregion

        #region 积分奖励
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public double? Points { get; set; }
        /// <summary>
        /// 每位用户领取限制
        /// </summary>
        public long GetLimit { get; set; }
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
        /// <summary>
        /// 抽奖机会版本：2-新版2.0
        /// </summary>
        public int LotteryVersion { get; set; }
        /// <summary>
        /// 抽奖地址
        /// </summary>
        public string LotteryUrl { get; set; }
        /// <summary>
        /// 抽奖开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LotteryTimeBegin { get; set; }
        /// <summary>
        /// 抽奖结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LotteryTimeEnd { get; set; }
        #endregion
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }

    }

    /// <summary>
    /// 加企微签到配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WecomConfigInfo
    {
        /// <summary>
        /// 企微二维码配置ID
        /// </summary>
        public string ConfigID { get; set; }

        /// <summary>
        /// 企微二维码码ID
        /// </summary>
        public string QrCodeID { get; set; }

        /// <summary>
        /// 支持多次添加企微
        /// </summary>
        public bool SupportMulti { get; set; }

        /// <summary>
        /// 加企微主标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 加企微副标题
        /// </summary>
        public string SubTitle { get; set; }
    }
}
