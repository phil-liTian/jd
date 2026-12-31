
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Park.Entity.DZCommonRightSet;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 定制 公共权益规则配置 
    /// 1.享道出行，设置优惠金额，优惠过期时间(天)
    /// 2.三里屯 设置用户每日使用上限
    /// 3.
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DZCommonRightSet : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 1.享道出行
        /// </summary>
        public XDCXConfig XDCXConfigSet { get; set; }

        /// <summary>
        /// 2.三里屯
        /// </summary>
        public SltConfig SltConfigSet { get; set; }

        /// <summary>
        /// 3.太古汇
        /// </summary>
        public TghConfig TghConfigSet { get; set; }

        /// <summary>
        /// 4.天河城
        /// </summary>
        public ThcConfig ThcConfigSet { get; set; }

        /// <summary>
        /// 5.11230长沙金茂览秀城
        /// </summary>
        public JMLXCConfig JMLXCConfigSet { get; set; }

        /// <summary>
        /// 11248 GarlandSquare 花果园购物中心 定制会员权益
        /// </summary>
        public HgyConfig HgyConfigSet { get; set; }

        /// <summary>
        /// 11248 GarlandSquare 花果园购物中心 定制积分抵扣
        /// </summary>
        public HgyBonusConfig HgyBonusConfigSet { get; set; }

        /// <summary>
        /// 11586 IBC Mall 定制会员权益
        /// RightType=1|全免停车费
        /// </summary>
        public IBCMConfig IBCMConfigSet { get; set; }

        /// <summary>
        /// IGC会员优惠
        /// </summary>
        public IGCMember IGCMemberSet { get; set; }

        /// <summary>
        /// IGC券优惠
        /// </summary>
        public IGCCoupon IGCCouponSet { get; set; }

        /// <summary>
        /// 卓越定制券
        /// </summary>
        public ZYCoupon ZYCouponSet { get; set; }

        /// <summary>
        /// 卓越定制积分
        /// </summary>
        public ZYBonus ZYBonusSet { get; set; }

        /// <summary>
        /// 定制会员权益
        /// </summary>
        public MemberConfig MemberConfigSet { get; set; }

        /// <summary>
        /// 金茂定制会员权益
        /// </summary>
        public QDJMWMember QDJMWMemberSet { get; set; }


        /// <summary>
        /// 金茂限制 / 重庆悦荟购物中心限制
        /// </summary>
        public JMRightSet JMRightSetO { get; set; }

        /// <summary>
        ///  商场补贴定制
        /// </summary>
        public MallAllowanceSet MallAllowanceSetO { get; set; }

        /// <summary>
        /// 恒隆定制券
        /// </summary>
        public HLCoupon HLCouponSet { get; set; }

        /// <summary>
        /// 崇邦集团，定制手机号使用数量
        /// </summary>
        public CBMobile CBMobileSet { get; set; }

        /// <summary>
        /// 北京坊，定制每日可享抵扣金额上限
        /// </summary>
        public DayLimitSet DayLimitSets { get; set; }

        /// <summary>
        /// 北京国贸
        /// </summary>
        public GuoMaoUpperSet GuoMaoUpperSetO { get; set; }

        /// <summary>
        /// 周期限制
        /// </summary>
        public CycleLimitSet CycleLimitSetModel { get;set;}

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 0元限制
        /// </summary>
        public bool BonusZeroLimit { get; set; }

        /// <summary>
        /// 智选
        /// </summary>
        public bool BonusIsIntellegent { get; set; }

        /// <summary>
        /// 0元限制
        /// </summary>
        public bool MemberZeroLimit { get; set; }

        /// <summary>
        /// 智选
        /// </summary>
        public bool MemberIsIntellegent { get; set; }

        /// <summary>
        ///  券智选
        /// </summary>
        public bool CouponIsIntellegent { get; set; }

        /// <summary>
        ///  券是否允许超过实付
        /// </summary>
        public bool CouponCanExceed { get; set; }

        public DZCommonRightSet()
        {
            MemberIsIntellegent = false;
            MemberZeroLimit = false;
            BonusZeroLimit = false;
            BonusIsIntellegent = false;
            CouponIsIntellegent = false;
            CouponCanExceed = false;
            QDJMWMemberSet = new QDJMWMember();
            JMRightSetO =  new JMRightSet();
            XDCXConfigSet = new XDCXConfig();
            SltConfigSet = new SltConfig();
            TghConfigSet = new TghConfig() { TghCardSetList = new List<TghCardSet>() };
            ThcConfigSet = new ThcConfig();
            JMLXCConfigSet = new JMLXCConfig()
            {
                JMLXCCardScoreSetList = new List<JMLXCCardScoreSet>(),
                JMLXCCardRuleSetList = new List<JMLXCCardRuleSet>()
            };
            HgyConfigSet = new HgyConfig()
            {
                MemberRights = new List<MemberRight>()
            };
            HgyBonusConfigSet = new HgyBonusConfig
            {
                HgyCardScoreSetList = new List<HgyCardScoreSet>()
            };
            IBCMConfigSet = new IBCMConfig()
            {
                MemberRights = new List<MemberRight>()
            };
            IGCMemberSet = new IGCMember()
            {
                CardSetList = new List<IGCCardSet>()
            };
            IGCCouponSet = new IGCCoupon()
            {
                CardSetList = new List<IGCCouponCardSet>()
            };
            HLCouponSet = new HLCoupon()
            {
                CardSetList = new List<HLCouponCardSet>()
            };
            MallAllowanceSetO = new MallAllowanceSet()
            {
                MallAllowances = new List<MallAllowance>()
            };
            GuoMaoUpperSetO = new GuoMaoUpperSet();
            CBMobileSet = new CBMobile();
            DayLimitSets = new DayLimitSet();
            CreateTime = UpdateTime = DateTime.Now;
        }

        #region 享道出行 商场层
        public class XDCXConfig
        {
            /// <summary>
            /// 当日优惠上限类型
            /// 0为无优惠 ,1为有优惠，
            /// </summary>
            public int DayTopType { get; set; }

            /// <summary>
            /// 抵扣金额（分）
            /// </summary>
            public int Amount { get; set; }

            /// <summary>
            /// 过期时间 默认14天有效 包含当天
            /// </summary>
            public long ExpireDays { get; set; }

            /// <summary>
            /// 是否显示遮罩广告
            /// </summary>
            public bool IsShow { get; set; }

            /// <summary>
            /// 遮罩广告图片
            /// </summary>
            public string Photo { get; set; }

            /// <summary>
            /// 跳转链接
            /// </summary>
            public string Url { get; set; }
        }
        #endregion

        #region 三里屯 定制积分
        public class SltConfig
        {
            /// <summary>
            /// 用户每日使用上限 0|不限
            /// </summary>
            public int UsedTotalDaily { get; set; }

            #region 黑钻卡 定制配置
            /// <summary>
            /// 金额补贴 （分）
            /// </summary>
            public int AmountOffset { get; set; }

            /// <summary>
            /// 时长补贴（分钟）
            /// </summary>
            public int TimeOffset { get; set; }
            #endregion
        }
        #endregion

        #region 太古汇 定制会员权益
        public class TghConfig
        {
            /// <summary>
            /// 每日节点时间 0-24
            /// </summary>
            public int DayOfTime { get; set; }

            /// <summary>
            /// 各种卡 条件设置
            /// </summary>
            public List<TghCardSet> TghCardSetList { get; set; }

            /// <summary>
            /// 每日 每个用户/车辆一次最多使用停车券数量 0|不限
            /// </summary>
            public int? UsedNumberDailyLimit { get; set; }
        }

        /// <summary>
        /// 各种卡 条件设置
        /// </summary>
        public class TghCardSet
        {

            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardGradeID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardGradeTitle { get; set; }

            /// <summary>
            /// 会员标签
            /// </summary>
            public string MemberTags { get; set; }

            /// <summary>
            /// 消费门槛 用户在不同商户消费XX门槛（笔数）
            /// </summary>
            public int ShopConsumptionCount { get; set; }

            /// <summary>
            /// 优惠时长 小时
            /// </summary>
            public int DiscountTimeHours { get; set; }

            /// <summary>
            /// 优惠时长内 优惠至XX（分）
            /// </summary>
            public int DiscountedAmount { get; set; }
        }
        #endregion

        #region 天河城 券
        public class ThcConfig
        {
            /// <summary>
            /// 每日 每个用户/车辆一次最多使用停车券数量 0|不限
            /// </summary>
            public int? UsedNumberDailyLimit { get; set; }
        }
        #endregion

        #region 长沙金茂览秀城
        public class JMLXCConfig
        {
            public List<JMLXCCardScoreSet> JMLXCCardScoreSetList { get; set; }

            public List<JMLXCCardRuleSet> JMLXCCardRuleSetList { get; set; }
        }

        /// <summary>
        /// 各种卡 积分减免设置
        /// </summary>
        public class JMLXCCardScoreSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardGradeID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardGradeTitle { get; set; }

            /// <summary>
            /// 序号
            /// </summary>
            public int IndexValue { get; set; }
            /// <summary>
            /// 积分数 或 金额（分）
            /// </summary>
            public double Score { get; set; }
            /// <summary>
            /// 抵扣金额（分）
            /// </summary>
            public double Price { get; set; }
        }

        /// <summary>
        /// 各种卡 规则设置
        /// </summary>
        public class JMLXCCardRuleSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardGradeID { get; set; }

            /// <summary>
            /// 每日 每个用户/车辆一次最多使用停车券数量 0|不限
            /// </summary>
            public int UsedBonusDailyLimit { get; set; }
        }
        #endregion

        #region GarlandSquare 花果园购物中心
        public class HgyConfig
        {
            /// <summary>
            /// 有效开始时间
            /// </summary>
            public string EffectiveStartTime { get; set; }

            /// <summary>
            /// 0|当天，1|当天至下一天
            /// </summary>
            public int ByDay { get; set; }

            /// <summary>
            /// 有效结束时间
            /// </summary>
            public string EffectiveEndTime { get; set; }

            /// <summary>
            /// 会员权益
            /// </summary>
            public List<MemberRight> MemberRights { get; set; }
        }

        #endregion

        #region GarlandSquare 花果园购物中心
        public class HgyBonusConfig
        {
            /// <summary>
            /// 有效开始时间
            /// </summary>
            public string EffectiveStartTime { get; set; }

            /// <summary>
            /// 0|当天，1|当天至下一天
            /// </summary>
            public int ByDay { get; set; }

            /// <summary>
            /// 有效结束时间
            /// </summary>
            public string EffectiveEndTime { get; set; }

            /// <summary>
            /// 使用限制  1:每天x次|0:不限
            /// </summary>
            public int LimitType { get; set; }

            /// <summary>
            /// 使用限制 设定每天次数
            /// </summary>
            public int UseCount { get; set; }

            /// <summary>
            /// 抵扣类型 0|金额，1|时长
            /// </summary>
            public int DeductType { get; set; }

            public List<HgyCardScoreSet> HgyCardScoreSetList { get; set; }

        }

        /// <summary>
        /// 各种卡 积分减免设置
        /// </summary>
        public class HgyCardScoreSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardGradeID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardGradeTitle { get; set; }

            /// <summary>
            /// 序号
            /// </summary>
            public int IndexValue { get; set; }
            /// <summary>
            /// 积分数 或 金额（分）
            /// </summary>
            public double Score { get; set; }
            /// <summary>
            /// 抵扣金额（分）
            /// </summary>
            public double Price { get; set; }

            /// <summary>
            /// 抵扣时长（分钟）
            /// </summary>
            public int Minutes{ get; set; }
        }

        #endregion

        #region IBC Mall
        public class IBCMConfig
        {
            /// <summary>
            /// 会员权益
            /// </summary>
            public List<MemberRight> MemberRights { get; set; }

            /// <summary>
            /// 智选
            /// </summary>
            public bool IsIntellegent { get; set; }
        }
        #endregion

        #region IGC
        /// <summary>
        /// IGC会员优惠配置
        /// </summary>
        public class IGCMember
        {
            /// <summary>
            ///  智选
            /// </summary>
            public bool IsIntellegent { get; set; }

            /// <summary>
            /// 各种卡 条件设置
            /// </summary>
            public List<IGCCardSet> CardSetList { get; set; }
        }
        /// <summary>
        /// IGC停车券优惠配置
        /// </summary>
        public class IGCCoupon
        {
            /// <summary>
            ///  智选
            /// </summary>
            public bool IsIntellegent { get; set; }

            /// <summary>
            /// 是否允许超过实付
            /// </summary>
            public bool CouponCanExceed { get; set; }
            /// <summary>
            /// 各种卡 条件设置
            /// </summary>
            public List<IGCCouponCardSet> CardSetList { get; set; }
        }
        /// <summary>
        /// 对应卡配置信息
        /// </summary>
        public class IGCCardSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardTitle { get; set; }

            /// <summary>
            /// 消费门槛  消费满xxxx元，享受（单选）xxxx元；（单选）xxx分钟优惠
            /// </summary>
            public int ConsumAmount { get; set; }

            /// <summary>
            /// 优惠类型
            /// </summary>
            public MallAllowanceType RightType { get; set; }

            /// <summary>
            /// 优惠时长 分钟
            /// </summary>
            public int FreeTime { get; set; }

            /// <summary>
            /// 优惠时长内 优惠至XX（分）
            /// </summary>
            public int FreeAmount { get; set; }

            /// <summary>
            /// 获取hash值
            /// </summary>
            /// <returns></returns>
            public override int GetHashCode()
            {
                return string.Concat(CardID, RightType, FreeTime, FreeAmount).GetHashCode();
            }

            /// <summary>
            /// 获取hash值
            /// </summary>
            /// <returns></returns>
            public int GetKey()
            {
                return string.Concat(CardID, (int)RightType, FreeTime, FreeAmount).GetHashCode();
            }
        }
        /// <summary>
        /// 对应的卡配置
        /// </summary>
        public class IGCCouponCardSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardTitle { get; set; }
            /// <summary>
            /// 工作日使用数量
            /// </summary>
            public int WorkDayNum { get; set; }
            /// <summary>
            /// 工作日不限使用
            /// </summary>

            public bool WorkDayNumNoLimit { get; set; }
            /// <summary>
            /// 节假日使用数量
            /// </summary>
            public int HoliDayNum { get; set; }
            /// <summary>
            /// 节假日不限制使用
            /// </summary>
            public bool HoliDayNumNoLimit { get; set; }
        }

        #endregion

        #region 青岛金茂湾会员
        public class QDJMWMember
        {
            /// <summary>
            /// 车牌使用限制是否打开
            /// </summary>
            public bool IsOpen { get; set; }

            /// <summary>
            /// 车牌使用限制数量
            /// </summary>
            public int UsedNumberDailyLimit { get; set; }

            /// <summary>
            /// 用户使用限制是否打开
            /// </summary>
            public bool IsOpenforUser { get; set; }

            /// <summary>
            /// 用户使用限使数量
            /// </summary>

            public int UsedNumberDailyLimitforUser { get; set; }
        }
        #endregion

        #region 卓越集团
        /// <summary>
        /// 
        /// </summary>
        public class ZYCouponMA
        {
            /// <summary>
            /// 时长
            /// </summary>
            public int Munite { get; set; }

            /// <summary>
            /// 金额
            /// </summary>
            public int Amount { get; set; }
        }

        /// <summary>
        /// 定制券
        /// </summary>
        public class ZYCoupon
        {
            /// <summary>
            /// 券使用限制  1:每天x张|0:不限|2:每次使用
            /// </summary>
            public int CouponLimitType { get; set; }

            /// <summary>
            /// 券使用限制 设定每天使用张数
            /// </summary>
            public int CouponUseNumber { get; set; }

            /// <summary>
            /// 券使用限制 设定每次使用张数
            /// </summary>
            public int CouponUseNumberEveryTime { get; set; }

            /// <summary>
            /// 券使用限制  1:每天x张|0:不限|2:每次使用(按照车牌)
            /// </summary>
            public int PlateNoCouponLimitType { get; set; }

            /// <summary>
            /// 券使用限制 设定每天使用张数（按照车牌）
            /// </summary>
            public int PlateNoCouponUseNumber { get; set; }

            /// <summary>
            /// 券使用限制 设定每次使用张数（按照车牌）
            /// </summary>
            public int PlateNoCouponUseNumberEveryTime { get; set; }

            /// <summary>
            /// 是否开启
            /// </summary>
            public bool IsOpen { get; set; }

            /// <summary>
            /// 时长（保留一下）
            /// </summary>
            [Obsolete]
            public int? Munite { get; set; }

            /// <summary>
            /// 金额（保留一下）
            /// </summary>
            [Obsolete]
            public int? Amount { get; set; }

            /// <summary>
            /// 配置对
            /// </summary>
            public List<ZYCouponMA> MAList { get; set; }

            /// <summary>
            /// 可与线下优惠同时使用 默认开启
            /// </summary>
            public bool CanUseWithOffline { get; set; } = true;
        }

        /// <summary>
        /// 定制积分
        /// </summary>
        public class ZYBonus
        {
            /// <summary>
            /// 积分规则
            /// </summary>
            public List<BonusRules> BonusRulesList { get; set; }

            /// <summary>
            /// 可与线下优惠同时使用 默认开启
            /// </summary>
            public bool CanUseWithOffline { get; set; } = true;
        }

        /// <summary>
        /// 积分规则
        /// </summary>
        public class BonusRules 
        {
            /// <summary>
            /// 规则生效时间段
            /// </summary>
            public BonusConvertTimeType BonusConvertTimeType { get; set; }

            /// <summary>
            /// 固定起始时段
            /// </summary>
            [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
            public DateTime PlanStartTime { get; set; }

            /// <summary>
            /// 固定结束时段
            /// </summary>
            [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
            public DateTime PlanEndTime { get; set; }

            /// <summary>
            /// 积分抵扣类型 0|积分抵扣金额  1|积分抵扣时长
            /// </summary>
            public int DeductionType { get; set; }

            /// <summary>
            /// 积分换算规则 多少积分换算X 金额|时长(积分)
            /// </summary>
            public double NewBonusConvertRules { get; set; }

            /// <summary>
            /// 积分换算规则 多少积分换算X元(元)
            /// </summary>
            public double NewBonusConvertUnit { get; set; }

            /// <summary>
            /// 积分换算规则 多少积分换算X时长数
            /// </summary>
            public double NewBonusConvertTime { get; set; }

            /// <summary>
            /// 积分换算规则 多少积分换算X时长(0：分钟|1：小时)
            /// </summary>
            public int NewBonusConvertTimeUnit { get; set; }

            /// <summary>
            /// 是否开启最小兑换单位
            /// </summary>
            public bool NewIsOpenBonusUnit { get; set; }

            /// <summary>
            /// 最小兑换单位（积分）
            /// </summary>
            public double LeastBonus { get; set; }

            /// <summary>
            /// 积分使用限制  0:每天x次|1:不限
            /// </summary>
            public int BonusLimitType { get; set; }

            /// <summary>
            /// 积分使用限制 设定每天次数
            /// </summary>
            public int Number { get; set; }

            /// <summary>
            /// 用户最多可使用积分
            /// </summary>
            public double MaxBonbus { get; set; }

            /// <summary>
            /// 积分规则配置状态
            /// </summary>
            public Status BonusRulesStatus { get; set; }
        }

        #endregion

        #region 分类会员权益

        /// <summary>
        /// 分类会员权益
        /// </summary>
        public class MemberConfig
        {
            /// <summary>
            /// 智选
            /// </summary>
            public bool IsIntellegent { get; set; }

            /// <summary>
            /// 各种卡 条件设置
            /// </summary>
            public List<MemberCardSet> CardSetList { get; set; }

        }


        /// <summary>
        /// 对应卡配置信息
        /// </summary>
        public class MemberCardSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardTitle { get; set; }

            /// <summary>
            ///  类型, 0: 节假日 1: 工作日
            /// </summary>
            public int CardType { get; set; }

            /// <summary>
            /// 优惠类型
            /// </summary>
            public MallAllowanceType RightType { get; set; }

            /// <summary>
            /// 优惠时长 分钟
            /// </summary>
            public int FreeTime { get; set; }

            /// <summary>
            /// 优惠时长内 优惠至XX（分）
            /// </summary>
            public int FreeAmount { get; set; }

            /// <summary>
            /// 获取hash值
            /// </summary>
            /// <returns></returns>
            public override int GetHashCode()
            {
                return string.Concat(CardID, CardType, RightType, FreeTime, FreeAmount).GetHashCode();
            }

            /// <summary>
            /// 获取hash值
            /// </summary>
            /// <returns></returns>
            public int GetKey()
            {
                return string.Concat(CardID, CardType, (int)RightType, FreeTime, FreeAmount).GetHashCode();
            }
        }

        #endregion


        #region 金茂限制
        /// <summary>
        /// 金茂限制
        /// </summary>
        public class JMRightSet
        {

            /// <summary>
            /// 每日使用限使数量
            /// </summary>
            public int DailyLimit { get; set; }
        }
        #endregion

        #region 恒隆定制券

        /// <summary>
        /// 恒隆定制券
        /// </summary>
        public class HLCoupon
        {
            /// <summary>
            ///  智选
            /// </summary>
            public bool IsIntellegent { get; set; }

            /// <summary>
            /// 是否允许超过实付
            /// </summary>
            public bool CouponCanExceed { get; set; }
            /// <summary>
            /// 各种卡 条件设置
            /// </summary>
            public List<HLCouponCardSet> CardSetList { get; set; }
        }

        /// <summary>
        /// 对应的卡配置
        /// </summary>
        public class HLCouponCardSet
        {
            /// <summary>
            /// 卡等级ID
            /// </summary>
            public long CardID { get; set; }

            /// <summary>
            /// 卡等级名称
            /// </summary>
            public string CardTitle { get; set; }
            /// <summary>
            /// 券使用限制  1:每天x张|0:不限|2:每次使用
            /// </summary>
            public int CouponLimitType { get; set; }

            /// <summary>
            /// 券使用限制 设定每天使用张数
            /// </summary>
            public int CouponUseNumber { get; set; }

            /// <summary>
            /// 券使用限制 设定每次使用张数
            /// </summary>
            public int CouponUseNumberEveryTime { get; set; }
        }

        #endregion

        #region
        public class MallAllowanceSet
        {
            /// <summary>
            /// 商场补贴 是否智选
            /// </summary>
            public bool MallAllowanceIsIntellegent { get; set; }

            /// <summary>
            /// 商场补贴
            /// </summary>
            public List<MallAllowance> MallAllowances { get; set; }

            /// <summary>
            /// 商场补贴频次（0|首单免，1|每天一次）
            /// </summary>
            public int MallAllowanceFrequency { get; set; }

            /// <summary>
            /// 补贴开始时间
            /// </summary>
            [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
            public DateTime? MallAllowanceStart { get; set; }

            /// <summary>
            /// 补贴结束时间
            /// </summary>
            [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
            public DateTime? MallAllowanceEnd { get; set; }

            /// <summary>
            /// 是否限制车牌次数
            /// </summary>
            public bool IsLimitPlate { get; set; }

            /// <summary>
            /// 车牌限制次数
            /// </summary>
            public long LimitPlateCount { get; set; }


        }
        #endregion

        #region 北京国贸
        /// <summary>
        /// 
        /// </summary>
        public class GuoMaoUpperSet
        {
            /// <summary>
            /// 券金额 上限
            /// </summary>
            public int CouponUpper { get; set; }

            /// <summary>
            /// 积分金额 上限
            /// </summary>
            public int BonusUpper { get; set; }
        }

        #endregion

        #region

        public class CBMobile 
        {
            /// <summary>
            /// 每日 上限
            /// </summary>
            public int DayLimitCount { get; set; }

            /// <summary>
            /// 每月 上限
            /// </summary>
            public int MonthLimitCount { get; set; }
        }

        #endregion

        #region 每日上限

        public class DayLimitSet
        {
            /// <summary>
            /// 商场停车券 每日 上限
            /// </summary>
            public int CouponAmount { get; set; }

            /// <summary>
            /// 商场积分抵扣Pro 每日 上限
            /// </summary>
            public int ProBonusAmount { get; set; }
        }

        #endregion

        #region 周期限制

        public class CycleLimitSet
        {
            /// <summary>
            /// 日：1，周：2，月：3，年：4
            /// </summary>
            public int CycleLimitType { get; set; }

            /// <summary>
            /// 限制数量
            /// </summary>
            public int CycleLimitCount { get; set; }
        }

        #endregion
    }
}
