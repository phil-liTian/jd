package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import com.jd.mallcoo.mp.pojo.entity.common.WeixinRelay;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 营销活动实体类
 */
@Data
@Document(collection = "Promotion")
public class Promotion implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 所在商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 所在商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 活动用途
     */
    @Field("UsedForType")
    private Integer usedForType;

    /**
     * 自定义分类ID(一级)
     */
    @Field("CategoryID")
    private Long categoryID;

    /**
     * 自定义分类名称(一级)
     */
    @Field("CategoryName")
    private String categoryName;

    /**
     * 自定义分类ID(二级)
     */
    @Field("SubCategoryID")
    private Long subCategoryID;

    /**
     * 自定义分类名称(二级)
     */
    @Field("SubCategoryName")
    private String subCategoryName;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 副标题
     */
    @Field("SubTitle")
    private String subTitle;

    /**
     * 规则
     */
    @Field("Pact")
    private String pact;

    /**
     * 活动开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 展示开始时间
     */
    @Field("ShowStartTime")
    private LocalDateTime showStartTime;

    /**
     * 展示结束时间
     */
    @Field("ShowEndTime")
    private LocalDateTime showEndTime;

    /**
     * 发布时间（开始，在APP上显示的时间）
     */
    @Field("PublishStartTime")
    private LocalDateTime publishStartTime;

    /**
     * 发布时间（结束，在APP上取消显示的时间）
     */
    @Field("PublishEndTime")
    private LocalDateTime publishEndTime;

    /**
     * 排序权重
     */
    @Field("Rank")
    private Integer rank;

    /**
     * 是否需要报名
     */
    @Field("IsNeedSign")
    private Boolean isNeedSign;

    /**
     * 报名开始时间
     */
    @Field("SignStartTime")
    private LocalDateTime signStartTime;

    /**
     * 报名结束时间
     */
    @Field("SignEndTime")
    private LocalDateTime signEndTime;

    /**
     * 是否需要审核
     */
    @Field("IsAudit")
    private Boolean isAudit;

    /**
     * 是否需要绑定手机号
     */
    @Field("IsBindMobile")
    private Boolean isBindMobile;

    /**
     * 自动不通过时间
     */
    @Field("NoPassTime")
    private LocalDateTime noPassTime;

    /**
     * 是否隐藏活动名额
     */
    @Field("IsHideSignCount")
    private Boolean isHideSignCount;

    /**
     * 是否需要填写报名信息
     */
    @Field("IsWriteRI")
    private Boolean isWriteRI;

    /**
     * 是否限制会员等级
     */
    @Field("IsNeedCardType")
    private Boolean isNeedCardType;

    /**
     * 是否选择了所有会员等级
     */
    @Field("IsAllCardType")
    private Boolean isAllCardType;

    /**
     * 参与商场会员卡类型ID
     */
    @Field("MallCardTypeIDList")
    private List<Long> mallCardTypeIDList;

    /**
     * 是否包含付费会员
     */
    @Field("IsIncludeVipCard")
    private Boolean isIncludeVipCard = false;

    /**
     * VIP会员卡类型ID
     */
    @Field("VipCardTypeIDList")
    private List<Long> vipCardTypeIDList;

    /**
     * 参与Vip会员卡类型名称,逗号分隔
     */
    @Field("VipCardTypeName")
    private String vipCardTypeName;

    /**
     * 参与商场会员卡类型名称,逗号分隔
     */
    @Field("MallCardTypeName")
    private String mallCardTypeName;

    /**
     * 总人数限制
     */
    @Field("TotalCountLimit")
    private Integer totalCountLimit;

    /**
     * 报名总人数
     */
    @Field("TotalSignCount")
    private Integer totalSignCount;

    /**
     * 是否开启限制报名次数
     */
    @Field("IsSignLimit")
    private Boolean isSignLimit;

    /**
     * 限制报名次数
     */
    @Field("SignLimitCount")
    private Integer signLimitCount;

    /**
     * 单场次最多可报名次数
     */
    @Field("SingleSignCount")
    private Integer singleSignCount;

    /**
     * 头图
     */
    @Field("Photo")
    private String photo;

    /**
     * 图片用于列表(小图)
     */
    @Field("PhotoForList")
    private String photoForList;

    /**
     * 图片用于列表(中图)
     */
    @Field("MidPhotoForList")
    private String midPhotoForList;

    /**
     * 活动详情（多图文列表）
     */
    @Field("ArticleList")
    private List<PromotionArticle> articleList;

    /**
     * 活动详情（富文本框）
     */
    @Field("Article")
    private String article;

    /**
     * 不在活动列表中展示
     */
    @Field("NotShowInList")
    private Boolean notShowInList;

    /**
     * 用户可否分享与转发
     */
    @Field("CanWeixinShare")
    private Boolean canWeixinShare;

    /**
     * 微信转发
     */
    @Field("WeixinRelay")
    private WeixinRelay weixinRelay;

    /**
     * 分享次数条件
     */
    @Field("ShareCount")
    private Long shareCount;

    /**
     * 分享获得积分
     */
    @Field("ShareBonus")
    private Long shareBonus;

    /**
     * 分享最多可获得积分
     */
    @Field("MaxShareBonus")
    private Long maxShareBonus;

    /**
     * 奖励计划集合
     */
    @Field("RewardPlanList")
    private List<RewardPlan> rewardPlanList;

    /**
     * 券系统类型 1.猫酷券系统 2.集团券系统
     */
    @Field("CouponSysType")
    private Integer couponSysType;

    /**
     * 展示券库存
     */
    @Field("IsShowLeftCouponCount")
    private Boolean isShowLeftCouponCount;

    /**
     * 优惠会员的领取限制
     */
    @Field("MemberLimit")
    private MemberLimit memberLimit;

    /**
     * 是否用户大礼包
     */
    @Field("IsGiftPackage")
    private Boolean isGiftPackage;

    /**
     * 活动报名字段
     */
    @Field("PSingleFieldList")
    private List<PromotionSignField> pSingleFieldList;

    /**
     * 是否是多场次
     */
    @Field("IsMultiSession")
    private Boolean isMultiSession;

    /**
     * 场次类型 1|单场次 2|多场次 3|周期场次
     */
    @Field("SessionType")
    private Integer sessionType;

    /**
     * 多场次类型 0、按自定义；1、按循环周期
     */
    @Field("MultiSessionType")
    private Integer multiSessionType = 0;

    /**
     * 周期循环时间
     */
    @Field("TimeStamp")
    private Long timeStamp = 0L;

    /**
     * 报名是否需要费用
     */
    @Field("IsNeedFee")
    private Boolean isNeedFee;

    /**
     * 报名是否隐藏免费报名提示
     */
    @Field("IsHideFeeTip")
    private Boolean isHideFeeTip;

    /**
     * 支付类型
     */
    @Field("PayType")
    private Integer payType;

    /**
     * 总价
     */
    @Field("TotalAmount")
    private BigDecimal totalAmount;

    /**
     * 需支付现金
     */
    @Field("PayAmount")
    private BigDecimal payAmount;

    /**
     * 是否需要扣减积分
     */
    @Field("IsDeductionBonus")
    private Boolean isDeductionBonus;

    /**
     * 扣减的积分值
     */
    @Field("DeductionBonus")
    private BigDecimal deductionBonus;

    /**
     * 不同卡类型的会员优惠
     */
    @Field("MemberBenefitList")
    private List<MemberBenefit> memberBenefitList;

    /**
     * 版本 1：老版本；2：新版本；3：选择多个场次或者报名多次的版本;4：接入优惠核心;5、支持活动报名费用更改
     */
    @Field("Version")
    private Integer version;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 优惠核心ID
     */
    @Field("CommpageID")
    private String commpageID;

    /**
     * 活动是否打开参与权益限制
     */
    @Field("IsJoinDiscount")
    private Boolean isJoinDiscount;

    /**
     * 是否开启防刷验证
     */
    @Field("IsAntiBrushing")
    private Boolean isAntiBrushing;

    /**
     * 报名是否支持退款
     */
    @Field("IsSupportRefund")
    private Boolean isSupportRefund = false;

    /**
     * 退款截止日期类型
     */
    @Field("RefundDateType")
    private Integer refundDateType;

    /**
     * 活动开始前多少小时
     */
    @Field("CountDownHour")
    private Integer countDownHour = 0;

    /**
     * 是否需要退款审核
     */
    @Field("IsRefundAudit")
    private Boolean isRefundAudit = false;

    /**
     * 是否自动审核
     */
    @Field("IsAutomaticAudit")
    private Boolean isAutomaticAudit = false;

    /**
     * 是否开启实名登记
     */
    @Field("IsOpenRealName")
    private Boolean isOpenRealName = false;

    /**
     * 是否按人次登记
     */
    @Field("IsRegisterByPersonTime")
    private Boolean isRegisterByPersonTime;

    /**
     * 是否支持小程序分享
     */
    @Field("IsSupportShare")
    private Boolean isSupportShare = true;

    /**
     * 小程序分享设置
     */
    @Field("AppletRelay")
    private WeixinRelay appletRelay;

    /**
     * 是否商户创建
     */
    @Field("IsMerchantCreation")
    private Boolean isMerchantCreation = false;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 是否需要商户审核
     */
    @Field("IsNeedMerchantReview")
    private Boolean isNeedMerchantReview = false;

    /**
     * 商户审核状态
     */
    @Field("MerchantReviewStatus")
    private Integer merchantReviewStatus;

    /**
     * 审核驳回描述
     */
    @Field("RejectRemark")
    private String rejectRemark;

    /**
     * 审核驳回描述历史
     */
    @Field("RejectRemarkHistory")
    private String rejectRemarkHistory;

    /**
     * 是否支持过期自动退
     */
    @Field("IsAutoExpiredRefund")
    private Boolean isAutoExpiredRefund = false;

    /**
     * 券规则ID
     */
    @Field("CouponRuleID")
    private String couponRuleID;

    /**
     * 视频地址
     */
    @Field("VideoUrl")
    private String videoUrl;

    /**
     * 是否使用适用范围
     */
    @Field("IsUseScope")
    private Boolean isUseScope = false;

    /**
     * 适用范围
     */
    @Field("IsOpenScope")
    private Boolean isOpenScope = false;

    /**
     * 券规则集合
     */
    @Field("CouponRuleIdList")
    private List<Long> couponRuleIdList;

    /**
     * 范围类型
     */
    @Field("ScopeType")
    private Integer scopeType;

    /**
     * 券对应商场or商家核销
     */
    @Field("PromotionCoupons")
    private List<PromotionCoupon> promotionCoupons;

    /**
     * 商户集合
     */
    @Field("ShopIDList")
    private List<Long> shopIDList;
}
