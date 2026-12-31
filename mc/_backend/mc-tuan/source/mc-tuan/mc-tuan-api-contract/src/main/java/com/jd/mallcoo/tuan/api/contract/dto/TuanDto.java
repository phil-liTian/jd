package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@EqualsAndHashCode(callSuper = true)
@Data
@Schema(description = "团购传输对象")
public class TuanDto extends BaseDTO {

    @Schema(description = "编号")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "类型 1 团购 2 拼团 3 秒杀")
    @JsonProperty("Type")
    private int type;

    @Schema(description = "开始时间")
    @JsonProperty("BeginTime")
    private long beginTime;

    @Schema(description = "开始时间")
    @JsonProperty("StrBeginTime")
    private String strBeginTime;

    @Schema(description = "库存")
    @JsonProperty("Stock")
    private int stock;

    @Schema(description = "结束时间")
    @JsonProperty("EndTime")
    private long endTime;

    @Schema(description = "结束时间")
    @JsonProperty("StrEndTime")
    private String strEndTime;

    @Schema(description = "大图")
    @JsonProperty("BigImage")
    private String bigImage;

    @Schema(description = "小图")
    @JsonProperty("SmallImage")
    private String smallImage;

    @Schema(description = "限购")
    @JsonProperty("BuyLimit")
    private int buyLimit;

    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    @Schema(description = "团购价")
    @JsonProperty("Price")
    private BigDecimal price;

    @Schema(description = "可退款")
    @JsonProperty("CanRefund")
    private boolean canRefund;

    @Schema(description = "券过期自动退款")
    @JsonProperty("ExpireAutoRefund")
    private boolean expireAutoRefund;

    @Schema(description = "是否开通付费会员专享")
    @JsonProperty("PaidMembersOnly")
    private boolean paidMembersOnly;

    @Schema(description = "商场设置的付费会员名称")
    @JsonProperty("PaidMembersName")
    private String paidMembersName;

    @Schema(description = "已购买人数")
    @JsonProperty("TotalSaled")
    private int totalSaled;

    @Schema(description = "特殊状态")
    @JsonProperty("Remarks")
    private List<Remark> remarks;

    @Schema(description = "是否隐藏预设购买人数")
    @JsonProperty("IsHidePresetBuy")
    private boolean isHidePresetBuy;

    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;

    @Schema(description = "拼主信息")
    @JsonProperty("GroupMasterInfos")
    private List<String> groupMasterInfos;

    @Schema(description = "拼团有效时间(秒数)")
    @JsonProperty("ExpireSeconds")
    private long expireSeconds;

    @Schema(description = "是否允许积分抵扣")
    @JsonProperty("IsAllowScoreDeduct")
    private boolean isAllowScoreDeduct;

    @Schema(description = "最高抵扣金额")
    @JsonProperty("MaxDeductAmount")
    private BigDecimal maxDeductAmount;

    @Schema(description = "最多使用积分")
    @JsonProperty("MaxDeductScore")
    private long maxDeductScore;

    @Schema(description = "最小抵现积分")
    @JsonProperty("MinDeductScore")
    private long minDeductScore;

    @Schema(description = "最小可抵扣金额(以分为单位)")
    @JsonProperty("MinDeductAmount")
    private BigDecimal minDeductAmount;

    @Schema(description = "成团人数")
    @JsonProperty("GroupPeopleNumber")
    private int groupPeopleNumber;

    @Schema(description = "拼主价")
    @JsonProperty("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    @Schema(description = "团购价需支付金额")
    @JsonProperty("TuanPayAmount")
    private BigDecimal tuanPayAmount;

    @Schema(description = "拼团价需支付金额")
    @JsonProperty("GroupPayAmount")
    private BigDecimal groupPayAmount;

    @Schema(description = "团购价需支付积分")
    @JsonProperty("TuanPayScore")
    private long tuanPayScore;

    @Schema(description = "拼团价需支付积分")
    @JsonProperty("GroupPayScore")
    private long groupPayScore;

    @Schema(description = "是否支持动态抵扣积分")
    @JsonProperty("IsAllowDynamicDeduct")
    private boolean isAllowDynamicDeduct;

    @Schema(description = "拼主价需支付金额")
    @JsonProperty("GroupMasterPayAmount")
    private BigDecimal groupMasterPayAmount;

    @Schema(description = "拼主价需支付积分")
    @JsonProperty("GroupMasterPayScore")
    private long groupMasterPayScore;

    @Schema(description = "是否兼容全积分支付，用于兼容老版本积分支付")
    @JsonProperty("IsCompatFullScore")
    private boolean isCompatFullScore;

    @Schema(description = "限购参数")
    @JsonProperty("BuyLimitParams")
    private BuyLimitEntity buyLimitParams = new BuyLimitEntity();

    @Schema(description = "营销活动数据")
    @JsonProperty("ActivityInfo")
    private ActivityInfoEntity activityInfo;

    @Schema(description = "会员卡优惠参数")
    @JsonProperty("MemberCardDiscountParams")
    private MemberCardDiscountEntity memberCardDiscountParams = new MemberCardDiscountEntity();

    @Schema(description = "是否支持分账")
    @JsonProperty("EnableShareProfit")
    private boolean enableShareProfit;
}