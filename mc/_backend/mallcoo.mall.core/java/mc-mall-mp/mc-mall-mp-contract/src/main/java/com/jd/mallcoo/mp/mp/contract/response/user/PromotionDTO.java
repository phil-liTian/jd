package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 营销活动DTO
 */
@Data
@Schema(description = "营销活动")
public class PromotionDTO {

    @JsonProperty("ID")
    @Schema(description = "自增主键")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "所在商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "所在商场名称")
    private String mallName;

    @JsonProperty("UsedForType")
    @Schema(description = "活动用途")
    private Integer usedForType;

    @JsonProperty("CategoryID")
    @Schema(description = "自定义分类ID(一级)")
    private Long categoryID;

    @JsonProperty("CategoryName")
    @Schema(description = "自定义分类名称(一级)")
    private String categoryName;

    @JsonProperty("SubCategoryID")
    @Schema(description = "自定义分类ID(二级)")
    private Long subCategoryID;

    @JsonProperty("SubCategoryName")
    @Schema(description = "自定义分类名称(二级)")
    private String subCategoryName;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("SubTitle")
    @Schema(description = "副标题")
    private String subTitle;

    @JsonProperty("Pact")
    @Schema(description = "规则")
    private String pact;

    @JsonProperty("StartTime")
    @Schema(description = "活动开始时间")
    private LocalDateTime startTime;

    @JsonProperty("EndTime")
    @Schema(description = "活动结束时间")
    private LocalDateTime endTime;

    @JsonProperty("ShowStartTime")
    @Schema(description = "展示开始时间")
    private LocalDateTime showStartTime;

    @JsonProperty("ShowEndTime")
    @Schema(description = "展示结束时间")
    private LocalDateTime showEndTime;

    @JsonProperty("PublishStartTime")
    @Schema(description = "发布时间（开始）")
    private LocalDateTime publishStartTime;

    @JsonProperty("PublishEndTime")
    @Schema(description = "发布时间（结束）")
    private LocalDateTime publishEndTime;

    @JsonProperty("Rank")
    @Schema(description = "排序权重")
    private Integer rank;

    @JsonProperty("IsNeedSign")
    @Schema(description = "是否需要报名")
    private Boolean isNeedSign;

    @JsonProperty("SignStartTime")
    @Schema(description = "报名开始时间")
    private LocalDateTime signStartTime;

    @JsonProperty("SignEndTime")
    @Schema(description = "报名结束时间")
    private LocalDateTime signEndTime;

    @JsonProperty("IsAudit")
    @Schema(description = "是否需要审核")
    private Boolean isAudit;

    @JsonProperty("IsBindMobile")
    @Schema(description = "是否需要绑定手机号")
    private Boolean isBindMobile;

    @JsonProperty("NoPassTime")
    @Schema(description = "自动不通过时间")
    private LocalDateTime noPassTime;

    @JsonProperty("IsHideSignCount")
    @Schema(description = "是否隐藏活动名额")
    private Boolean isHideSignCount;

    @JsonProperty("IsWriteRI")
    @Schema(description = "是否需要填写报名信息")
    private Boolean isWriteRI;

    @JsonProperty("IsNeedCardType")
    @Schema(description = "是否限制会员等级")
    private Boolean isNeedCardType;

    @JsonProperty("IsAllCardType")
    @Schema(description = "是否选择了所有会员等级")
    private Boolean isAllCardType;

    @JsonProperty("MallCardTypeIDList")
    @Schema(description = "参与商场会员卡类型ID")
    private List<Long> mallCardTypeIDList;

    @JsonProperty("IsIncludeVipCard")
    @Schema(description = "是否包含付费会员")
    private Boolean isIncludeVipCard;

    @JsonProperty("VipCardTypeIDList")
    @Schema(description = "VIP会员卡类型ID")
    private List<Long> vipCardTypeIDList;

    @JsonProperty("VipCardTypeName")
    @Schema(description = "参与Vip会员卡类型名称")
    private String vipCardTypeName;

    @JsonProperty("MallCardTypeName")
    @Schema(description = "参与商场会员卡类型名称")
    private String mallCardTypeName;

    @JsonProperty("TotalCountLimit")
    @Schema(description = "总人数限制")
    private Integer totalCountLimit;

    @JsonProperty("TotalSignCount")
    @Schema(description = "报名总人数")
    private Integer totalSignCount;

    @JsonProperty("IsSignLimit")
    @Schema(description = "是否开启限制报名次数")
    private Boolean isSignLimit;

    @JsonProperty("SignLimitCount")
    @Schema(description = "限制报名次数")
    private Integer signLimitCount;

    @JsonProperty("SingleSignCount")
    @Schema(description = "单场次最多可报名次数")
    private Integer singleSignCount;

    @JsonProperty("Photo")
    @Schema(description = "头图")
    private String photo;

    @JsonProperty("PhotoForList")
    @Schema(description = "图片用于列表(小图)")
    private String photoForList;

    @JsonProperty("MidPhotoForList")
    @Schema(description = "图片用于列表(中图)")
    private String midPhotoForList;

    @JsonProperty("Article")
    @Schema(description = "活动详情（富文本框）")
    private String article;

    @JsonProperty("NotShowInList")
    @Schema(description = "不在活动列表中展示")
    private Boolean notShowInList;

    @JsonProperty("CanWeixinShare")
    @Schema(description = "用户可否分享与转发")
    private Boolean canWeixinShare;

    @JsonProperty("ShareCount")
    @Schema(description = "分享次数条件")
    private Long shareCount;

    @JsonProperty("ShareBonus")
    @Schema(description = "分享获得积分")
    private Long shareBonus;

    @JsonProperty("MaxShareBonus")
    @Schema(description = "分享最多可获得积分")
    private Long maxShareBonus;

    @JsonProperty("CouponSysType")
    @Schema(description = "券系统类型")
    private Integer couponSysType;

    @JsonProperty("IsShowLeftCouponCount")
    @Schema(description = "展示券库存")
    private Boolean isShowLeftCouponCount;

    @JsonProperty("IsGiftPackage")
    @Schema(description = "是否用户大礼包")
    private Boolean isGiftPackage;

    @JsonProperty("IsMultiSession")
    @Schema(description = "是否是多场次")
    private Boolean isMultiSession;

    @JsonProperty("SessionType")
    @Schema(description = "场次类型")
    private Integer sessionType;

    @JsonProperty("MultiSessionType")
    @Schema(description = "多场次类型")
    private Integer multiSessionType;

    @JsonProperty("TimeStamp")
    @Schema(description = "周期循环时间")
    private Long timeStamp;

    @JsonProperty("IsNeedFee")
    @Schema(description = "报名是否需要费用")
    private Boolean isNeedFee;

    @JsonProperty("IsHideFeeTip")
    @Schema(description = "报名是否隐藏免费报名提示")
    private Boolean isHideFeeTip;

    @JsonProperty("PayType")
    @Schema(description = "支付类型")
    private Integer payType;

    @JsonProperty("TotalAmount")
    @Schema(description = "总价")
    private BigDecimal totalAmount;

    @JsonProperty("PayAmount")
    @Schema(description = "需支付现金")
    private BigDecimal payAmount;

    @JsonProperty("IsDeductionBonus")
    @Schema(description = "是否需要扣减积分")
    private Boolean isDeductionBonus;

    @JsonProperty("DeductionBonus")
    @Schema(description = "扣减的积分值")
    private BigDecimal deductionBonus;

    @JsonProperty("Version")
    @Schema(description = "版本")
    private Integer version;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态")
    private String statusDesc;

    @JsonProperty("CreateTime")
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    @JsonProperty("CreatorID")
    @Schema(description = "记录创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;

    @JsonProperty("CommpageID")
    @Schema(description = "优惠核心ID")
    private String commpageID;

    @JsonProperty("IsJoinDiscount")
    @Schema(description = "活动是否打开参与权益限制")
    private Boolean isJoinDiscount;

    @JsonProperty("IsAntiBrushing")
    @Schema(description = "是否开启防刷验证")
    private Boolean isAntiBrushing;

    @JsonProperty("IsSupportRefund")
    @Schema(description = "报名是否支持退款")
    private Boolean isSupportRefund;

    @JsonProperty("RefundDateType")
    @Schema(description = "退款截止日期类型")
    private Integer refundDateType;

    @JsonProperty("CountDownHour")
    @Schema(description = "活动开始前多少小时")
    private Integer countDownHour;

    @JsonProperty("IsRefundAudit")
    @Schema(description = "是否需要退款审核")
    private Boolean isRefundAudit;

    @JsonProperty("IsAutomaticAudit")
    @Schema(description = "是否自动审核")
    private Boolean isAutomaticAudit;

    @JsonProperty("IsOpenRealName")
    @Schema(description = "是否开启实名登记")
    private Boolean isOpenRealName;

    @JsonProperty("IsRegisterByPersonTime")
    @Schema(description = "是否按人次登记")
    private Boolean isRegisterByPersonTime;

    @JsonProperty("IsSupportShare")
    @Schema(description = "是否支持小程序分享")
    private Boolean isSupportShare;

    @JsonProperty("IsMerchantCreation")
    @Schema(description = "是否商户创建")
    private Boolean isMerchantCreation;

    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    @JsonProperty("ShopIDList")
    @Schema(description = "商户ID列表")
    private List<Long> shopIDList;

    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    @JsonProperty("IsNeedMerchantReview")
    @Schema(description = "是否需要商户审核")
    private Boolean isNeedMerchantReview;

    @JsonProperty("MerchantReviewStatus")
    @Schema(description = "商户审核状态")
    private Integer merchantReviewStatus;

    @JsonProperty("RejectRemark")
    @Schema(description = "审核驳回描述")
    private String rejectRemark;

    @JsonProperty("RejectRemarkHistory")
    @Schema(description = "审核驳回描述历史")
    private String rejectRemarkHistory;

    @JsonProperty("IsAutoExpiredRefund")
    @Schema(description = "是否支持过期自动退")
    private Boolean isAutoExpiredRefund;

    @JsonProperty("CouponRuleID")
    @Schema(description = "券规则ID")
    private String couponRuleID;

    @JsonProperty("CouponRuleIdList")
    @Schema(description = "券规则ID列表")
    private List<Long> couponRuleIdList;

    @JsonProperty("VideoUrl")
    @Schema(description = "视频地址")
    private String videoUrl;

    @JsonProperty("IsUseScope")
    @Schema(description = "是否使用适用范围")
    private Boolean isUseScope;

    @JsonProperty("IsOpenScope")
    @Schema(description = "适用范围")
    private Boolean isOpenScope;

    @JsonProperty("ScopeType")
    @Schema(description = "范围类型")
    private Integer scopeType;

    @JsonProperty("ArticleList")
    @Schema(description = "活动详情（多图文列表）")
    private List<PromotionArticleDTO> articleList;

    @JsonProperty("RewardPlanList")
    @Schema(description = "奖励计划集合")
    private List<RewardPlanDTO> rewardPlanList;

    @JsonProperty("MemberBenefitList")
    @Schema(description = "不同卡类型的会员优惠")
    private List<MemberBenefitDTO> memberBenefitList;

    @JsonProperty("PSingleFieldList")
    @Schema(description = "活动报名字段")
    private List<PromotionSignFieldDTO> pSingleFieldList;

    @JsonProperty("WeixinRelay")
    @Schema(description = "微信转发")
    private WeixinRelayDTO weixinRelay;

    @JsonProperty("AppletRelay")
    @Schema(description = "小程序分享设置")
    private WeixinRelayDTO appletRelay;

    @JsonProperty("MemberLimit")
    @Schema(description = "优惠会员的领取限制")
    private MemberLimitDTO memberLimit;

    @JsonProperty("PromotionCoupons")
    @Schema(description = "券对应商场or商家核销")
    private List<PromotionCouponDTO> promotionCoupons;
}
