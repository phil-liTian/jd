using Mc.Mall.Entity.Common;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动实体类
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]

    public class Promotion : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 所在商场名称
        /// </summary>
        [Description("商场名称")]
        public string MallName { get; set; }

        /// <summary>
        /// 活动用途
        /// </summary>
        [Description("活动用途")]
        public PromotionUsedForType UsedForType { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 自定义分类名称(一级)
        /// </summary>
        [Description("一级分类")]
        public string CategoryName { get; set; }

        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 自定义分类名称(二级)
        /// </summary>
        [Description("二级分类")]
        public string SubCategoryName { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Description("活动名称")]
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        [Description("活动副标题")]
        public string SubTitle { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        [Description("活动规则")]
        public string Pact { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("开始时间")]
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("结束时间")]
        public DateTime EndTime { get; set; }


        /// <summary>
        ///展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("展示开始时间")]
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        ///展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("展示结束时间")]
        public DateTime? ShowEndTime { get; set; }

        /// <summary>
        /// 发布时间（开始，在APP上显示的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("发布开始时间")]
        public DateTime PublishStartTime { get; set; }

        /// <summary>
        /// 发布时间（结束，在APP上取消显示的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("发布结束时间")]
        public DateTime PublishEndTime { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        #region 报名相关
        /// <summary>
        /// 是否需要报名
        /// </summary>
        [Description("是否需要报名")]
        public bool IsNeedSign { get; set; }

        /// <summary>
        ///报名开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("报名开始时间")]
        public DateTime? SignStartTime { get; set; }

        /// <summary>
        ///报名结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("报名结束时间")]
        public DateTime? SignEndTime { get; set; }

        /// <summary>
        /// 是否需要审核
        /// </summary>
        [Description("是否需要审核")]
        public bool IsAudit { get; set; }

        /// <summary>
        /// 是否需要绑定手机号
        /// </summary>
        [Description("是否需要绑定手机号")]
        public bool IsBindMobile { get; set; }

        /// <summary>
        /// 自动不通过时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("自动不通过时间")]
        public DateTime? NoPassTime { get; set; }

        /// <summary>
        /// 是否隐藏活动名额
        /// </summary>
        [Description("是否隐藏活动名额")]
        public bool IsHideSignCount { get; set; }

        /// <summary>
        /// 是否需要填写报名信息（RI：registration information）
        /// </summary>
        [Description("是否需要填写报名信息")]
        public bool IsWriteRI { get; set; }

        /// <summary>
        /// 开卡字段列表
        /// </summary>
        //public List<MallCardFieldsSetting> RequiredFieldsList { get; set; }

        /// <summary>
        /// 是否限制会员等级
        /// </summary>
        [Description("是否限制会员等级")]
        public bool IsNeedCardType { get; set; }

        /// <summary>
        /// 是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
        /// </summary>
        [Description("是否选择了所有会员等级")]
        public bool IsAllCardType { get; set; }

        /// <summary>
        ///参与商场会员卡类型ID
        /// </summary>
        public List<long> MallCardTypeIDList { get; set; }

        /// <summary>
        /// 是否包含付费会员
        /// </summary>
        [Description("是否包含付费会员")]
        public bool IsIncludeVipCard { get; set; } = false;


        /// <summary>
        ///VIP会员卡类型ID
        /// </summary>
        public List<long> VipCardTypeIDList { get; set; }

        /// <summary>
        ///参与Vip会员卡类型名称,逗号分隔
        /// </summary>
        [Description("限制会员卡")]
        public string VipCardTypeName { get; set; }

        /// <summary>
        ///参与商场会员卡类型名称,逗号分隔
        /// </summary>
        [Description("限制会员卡")]
        public string MallCardTypeName { get; set; }

        /// <summary>
        ///总人数限制
        /// </summary>
        [Description("总人数限制")]
        public int? TotalCountLimit { get; set; }
        /// <summary>
        /// 报名总人数
        /// </summary>
        [Description("已报名人数")]
        public int TotalSignCount { get; set; }
        /// <summary>
        /// 是否开启限制报名次数
        /// </summary>
        [Description("是否开启限制报名次数")]
        public bool? IsSignLimit { get; set; }
        /// <summary>
        /// 限制报名次数【用户最多可报名次数】
        /// </summary>
        [Description("限制报名次数")]
        public int? SignLimitCount { get; set; }

        /// <summary>
        /// 单场次最多可报名次数【最大值等于限制报名次数】
        /// </summary>
        [Description("单场次最多可报名次数")]
        public int? SingleSignCount { get; set; }
        #endregion

        /// <summary>
        /// 头图
        /// </summary>
        [Description("活动头图")]
        public string Photo { get; set; }

        /// <summary>
        /// 图片用于列表(小图)
        /// </summary>
        [Description("活动小图")]
        public string PhotoForList { get; set; }

        /// <summary>
        /// 图片用于列表(中图)
        /// </summary>
        [Description("活动中图")]
        public string MidPhotoForList { get; set; }

        /// <summary>
        /// 活动详情（多图文列表）富文本框功能发布后该字段废弃
        /// </summary>
        [Description("活动详情图文")]
        public List<PromotionArticle> ArticleList { get; set; }

        /// <summary>
        /// 活动详情（富文本框）
        /// </summary>
        [Description("活动详情文本")]
        public string Article { get; set; }

        /// <summary>
        /// 不在活动列表中展示（true不展示，false才展示）
        /// </summary>
        [Description("是否在列表中展示")]
        public bool NotShowInList { get; set; }

        #region 分享
        /// <summary>
        /// 用户可否分享与转发
        /// </summary>
        [Description("用户可否分享与转发")]
        public bool CanWeixinShare { get; set; }

        /// <summary>
        /// 微信转发
        /// </summary>
        [Description("微信分享设置")]
        public WeixinRelay WeixinRelay { get; set; }

        /// <summary>
        /// 分享次数条件（每多少次得多少积分）
        /// </summary>
        [Description("分享次数条件（每多少次得多少积分）")]
        public long? ShareCount { get; set; }
        /// <summary>
        /// 分享获得积分（每多少次得多少积分，整数）
        /// </summary>
        [Description("分享获得积分（每多少次得多少积分，整数）")]
        public long? ShareBonus { get; set; }
        /// <summary>
        /// 分享最多可获得积分
        /// </summary>
        [Description("分享最多可获得积分")]
        public long? MaxShareBonus { get; set; }
        #endregion

        #region 领取卡券或积分
        /// <summary>
        /// 奖励计划集合
        /// </summary>
        [Description("优惠券列表")]
        public List<RewardPlan> RewardPlanList { get; set; }
        #endregion

        /// <summary>
        ///  1.猫酷券系统  2.集团券系统(印力券)
        /// </summary>
        public int CouponSysType { get; set; }

        /// <summary>
        /// 展示券库存
        /// </summary>
        [Description("是否展示券库存")]
        public bool IsShowLeftCouponCount { get; set; }

        #region 优惠的会员领取限制
        /// <summary>
        /// 优惠会员的领取限制
        /// </summary>
        [Description("优惠的会员领取限制")]
        public MemberLimit MemberLimit { get; set; }
        #endregion

        #region
        /// <summary>
        /// 是否用户大礼包
        /// </summary>
        [Description("是否用户大礼包")]
        public bool IsGiftPackage { get; set; }
        #endregion

        #region 活动报名字段

        /// <summary>
        /// 活动报名字段
        /// </summary>
        [Description("活动报名需填写的信息")]
        public List<PromotionSignField> PSingleFieldList { get; set; }

        #endregion

        #region 多场次相关

        /// <summary>
        /// 是否是多场次
        /// </summary>
        [Description("是否是多场次")]
        public bool IsMultiSession;

        /// <summary>
        /// 场次类型 1|单场次 2|多场次 3|周期场次
        /// </summary>
        [Description("场次类型")]
        public PromotionSessionType SessionType;

        /// <summary>
        /// 多场次类型【0、按自定义；1、按循环周期】
        /// </summary>
        public int MultiSessionType { get; set; } = 0;
        /// <summary>
        /// 周期循环时间
        /// </summary>
        public long TimeStamp { get; set; } = 0;
        #endregion

        #region 支付费用相关
        /// <summary>
        /// 报名是否需要费用
        /// </summary>
        [Description("报名是否需要费用")]
        public bool IsNeedFee;

        /// <summary>
        /// 报名是否隐藏免费报名提示
        /// </summary>
        [Description("是否隐藏免费报名提示")]
        public bool IsHideFeeTip;

        /// <summary>
        /// 支付类型
        /// </summary>
        [Description("支付类型")]
        public PromotionPayType PayType;

        /// <summary>
        /// 总价
        /// </summary>
        [Description("总价")]
        public double TotalAmount;

        /// <summary>
        /// 需支付现金
        /// </summary>
        [Description("需支付的现金")]
        public double PayAmount;

        /// <summary>
        /// 是否需要扣减积分（为兼容老数据，如果扣积分要设置为True）
        /// </summary>
        [Description("是否需要支付积分")]
        public bool IsDeductionBonus { get; set; }

        /// <summary>
        /// 扣减的积分值，与IsDeductionBonus组合使用（正数）
        /// </summary>
        [Description("需支付的积分")]
        public double DeductionBonus { get; set; }
        /// <summary>
        /// 不同卡类型的会员优惠
        /// </summary>
        public List<MemberBenefit> MemberBenefitList { get; set; }
        /// <summary>
        /// 1：老版本；2：新版本；3：选择多个场次或者报名多次的版本;4：接入优惠核心;5、支持活动报名费用更改
        /// </summary>
        public int Version;


        #endregion

        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        [Description("数据状态")]
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("数据创建时间")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        [Description("数据创建人ID")]
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        [Description("数据创建人名称")]
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("最后修改时间")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        [Description("最后修改人ID")]
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        [Description("最后修改人名称")]
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 优惠核心ID
        /// </summary>
        [Description("优惠核心ID")]
        public string CommpageID { get; set; }

        /// <summary>
        /// 活动是否打开参与权益限制
        /// </summary>
        [Description("是否打开参与权益限制")]
        public bool? IsJoinDiscount { get; set; }
        /// <summary>
        /// 是否开启防刷验证
        /// </summary>
        [Description("是否开启防刷验证")]
        public bool IsAntiBrushing { get; set; }
        /// <summary>
        /// 报名是否支持退款
        /// </summary>
        [Description("报名是否支持退款")]
        public bool IsSupportRefund { get; set; } = false;
        /// <summary>
        /// 退款截止日期类型【1、活动开始前多少小时；2、任意时段】
        /// </summary>
        [Description("退款截止日期类型")]
        public int RefundDateType { get; set; }
        /// <summary>
        /// 活动开始前多少小时
        /// </summary>
        [Description("开场前多少小时")]
        public int CountDownHour { get; set; } = 0;
        /// <summary>
        /// 是否需要退款审核
        /// </summary>
        [Description("退款是否需要审核")]
        public bool IsRefundAudit { get; set; } = false;
        /// <summary>
        /// 是否自动审核
        /// </summary>
        [Description("是否自动审核")]
        public bool IsAutomaticAudit { get; set; } = false;
        /// <summary>
        /// 是否开启实名登记
        /// </summary>
        [Description("是否开启实名登记")]
        public bool IsOpenRealName { get; set; } = false;
        /// <summary>
        /// 是否按人次登记
        /// </summary>
        [Description("是否按人次登记")]
        public bool IsRegisterByPersonTime { get; set; }
        /// <summary>
        /// 是否支持小程序分享
        /// </summary>
        [Description("是否支持小程序分享")]
        public bool IsSupportShare { get; set; } = true;
        /// <summary>
        /// 小程序分享设置
        /// </summary>
        [Description("小程序分享设置")]
        public WeixinRelay AppletRelay { get; set; }
        /// <summary>
        /// 是否商户创建
        /// </summary>
        [Description("是否商户创建")]
        public bool IsMerchantCreation { get; set; } = false;
        /// <summary>
        /// 商户ID
        /// </summary>
        [Description("商户ID")]
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 是否需要商户审核
        /// </summary>
        [Description("是否需要商户审核")]
        public bool IsNeedMerchantReview { get; set; } = false;
        /// <summary>
        /// 商户审核状态【商户创建活动并且需要审核时】
        /// </summary>
        [Description("商户审核状态")]
        public MerchantReviewStatus MerchantReviewStatus { get; set; }
        /// <summary>
        /// 审核驳回描述
        /// </summary>
        [Description("审核驳回描述")]
        public string RejectRemark { get; set; }
        /// <summary>
        /// 审核驳回描述历史
        /// </summary>
        [Description("审核驳回描述历史")]
        public string RejectRemarkHistory { get; set; }
        /// <summary>
        /// 是否支持过期自动退
        /// </summary>
        [Description("是否支持过期自动退")]
        public bool IsAutoExpiredRefund { get; set; } = false;

        /// <summary>
        /// 券规则ID【活动暂存情况下使用】
        /// </summary>
        [Description("券规则ID")]
        public string CouponRuleID { get; set; }
        /// <summary>
        /// 视频地址
        /// </summary>
        [Description("视频地址")]
        public string VideoUrl { get; set; }
        /// <summary>
        /// 是否使用适用范围
        /// </summary>
        [Description("是否使用适用范围")]
        public bool IsUseScope { get; set; } = false;
        /// <summary>
        /// 适用范围
        /// </summary>
        [Description("适用范围")]
        public bool IsOpenScope { get; set; } = false;
        /// <summary>
        /// 券规则集合
        /// </summary>
        [Description("券规则集合")]
        public List<long> CouponRuleIdList { get; set; }
        /// <summary>
        /// 范围类型【1、全场通用；2、适合商户】
        /// </summary>
        [Description("范围类型")]
        public int ScopeType { get; set; }
        /// <summary>
        /// 券对应商场or商家核销
        /// </summary>
        [Description("券规则对应核销方")]

        public List<PromotionCoupon> PromotionCoupons { get; set; }
        /// <summary>
        /// 商户集合
        /// </summary>
        [Description("商户集合")]
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public Promotion()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            CouponSysType = 1;
            MemberLimit = new MemberLimit();
            Version = 5;
            IsUseScope = false;
            IsOpenScope = false;
        }
    }

    /// <summary>
    /// 活动优惠对应券商场Or商户集合
    /// </summary>
    public class PromotionCoupon
    {
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleID { get; set; }
        /// <summary>
        /// 是否商场券
        /// </summary>
        public bool IsMallCoupon { get; set; }
        /// <summary>
        /// 券对应商户集合
        /// </summary>
        public List<long> ShopIDList { get; set; }
    }

    /// <summary>
    /// 活动图文
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionArticle
    {
        /// <summary>
        /// 图文内容
        /// </summary>
        [Description("图文内容")]
        public string Desc { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        [Description("图片地址")]
        public string ImgUrl { get; set; }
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
        [Description("起始日期")]
        public int StartDay { get; set; }
        /// <summary>
        /// 截止日期
        /// </summary>

        [Description("截至日期")]
        public int EndDay { get; set; }

        #region 券奖励
        /// <summary>
        /// 券ID
        /// </summary>
        [Description("券编号")]
        public long CardVoucherID { get; set; }

        /// <summary>
        /// 券名称(集团券会使用)
        /// </summary>
        [Description("券名称")]
        public string RewardTitle { get; set; }

        /// <summary>
        /// 卡券类型ID
        /// </summary>
        [Description("卡券类型ID")]
        public int CardVoucherTypeID { get; set; }
        /// <summary>
        /// 投放量
        /// </summary>
        [Description("投放量")]
        public long UseNumber { get; set; }
        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        [Description("是否开启每日无限领取")]
        public bool IsEDMaxGetInfinite { get; set; }
        /// <summary>
        /// 每日上限
        /// </summary>
        [Description("每日上限")]
        public long PerDayLimite { get; set; }
        /// <summary>
        /// 每日剩余上限
        /// </summary>
        [Description("每日上限剩余")]
        public long BalancePerDayLimite { get; set; }
        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        [Description("是否开启每人无限领取")]
        public bool IsEPMaxGetInfinite { get; set; }
        /// <summary>
        /// 每人至多领取
        /// </summary>
        [Description("每人至多领取")]
        public long PerLimit { get; set; }

        /// <summary>
        /// 每人每日至多领取
        /// </summary>
        [Description("每人每日之多领取")]
        public long EPEDMaxGet { get; set; }
        #endregion

        #region 积分奖励
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        [Description("奖励积分值")]
        public double? Points { get; set; }
        /// <summary>
        /// 每位用户领取限制
        /// </summary>
        [Description("美味用户领取积分上限")]
        public long GetLimit { get; set; }
        #endregion
        /// <summary>
        /// 奖励类型
        /// </summary>
        [Description("奖励类型")]
        public RewardType RewardType { get; set; }
        /// <summary>
        /// 卡券系统投放量ID
        /// </summary>
        [Description("卡券投放ID")]
        public long RefID { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class MemberLimit
    {
        /// <summary>
        /// 是否有领取限制
        /// </summary>
        [Description("是否有领取限制")]
        public bool IsGetLimit { get; set; }

        /// <summary>
        /// 领取限制类型：1|限定会员等级，2|指定会员专享
        /// </summary>
        [Description("领取限制类型")]
        public int LimitType { get; set; }

        /// <summary>
        ///会员卡类型IDList
        /// </summary>
        public List<long> MallCardTypeIDList { get; set; }

        /// <summary>
        ///会员卡类型名称,逗号分隔
        /// </summary>
        [Description("会员卡类型")]
        public string MallCardTypeName { get; set; }

        /// <summary>
        /// 注册开卡开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("注册开卡开始时间")]
        public DateTime? RegisterTimeStart { get; set; }
        /// <summary>
        /// 注册开卡结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Description("注册开卡结束")]
        public DateTime? RegisterTimeEnd { get; set; }
    }

    /// <summary>
    /// 会员优惠
    /// </summary>
    public class MemberBenefit
    {
        /// <summary>
        /// 会员类型编号
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 会员类型名称
        /// </summary>
        public string MallCardTypeName { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double BenefitAmount { get; set; }
        /// <summary>
        /// 优惠积分
        /// </summary>
        public double BenefitBonus { get; set; }
        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsSVip { get; set; }
    }
}
