package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 积分发放模型
 */
public class BonusPostCModel {

    @Schema(description = "历史总积分(异步加积分该值无效)")
    @JsonProperty("TotalBonus")
    private double totalBonus;

    @Schema(description = "当前可用积分(异步加积分该值无效)")
    @JsonProperty("Bonus")
    private double bonus;

    @Schema(description = "本次获取积分")
    @JsonProperty("GetBonus")
    private double getBonus;

    @Schema(description = "基础消费积分")
    @JsonProperty("BasicConsumeBonus")
    private double basicConsumeBonus;

    @Schema(description = "券奖励内容")
    @JsonProperty("CouponRewardTitle")
    private String couponRewardTitle;

    @Schema(description = "券规则ID")
    @JsonProperty("CouponRuleID")
    private long couponRuleId;

    @Schema(description = "抽奖奖励内容")
    @JsonProperty("LotteryRewardTitle")
    private String lotteryRewardTitle;

    @Schema(description = "抽奖奖励次数")
    @JsonProperty("LotteryCount")
    private int lotteryCount;

    @Schema(description = "抽奖ID")
    @JsonProperty("LotteryID")
    private long lotteryId;

    @Schema(description = "抽奖机会版本：2-新版2.0")
    @JsonProperty("LotteryVersion")
    private int lotteryVersion;

    @Schema(description = "抽奖地址")
    @JsonProperty("LotteryUrl")
    private String lotteryUrl;

    @JsonProperty("Park_Amount")
    private double parkAmount;

    @JsonProperty("Park_Bonus")
    private double parkBonus;

    @JsonProperty("Park_CurrentBonus")
    private double parkCurrentBonus;

    @JsonProperty("Park_SurplusAmount")
    private double parkSurplusAmount;

    @Schema(description = "描述信息")
    @JsonProperty("Desc")
    private String desc;

    @Schema(description = "奖励类型")
    @JsonProperty("RewardType")
    private Integer rewardType;

    @Schema(description = "业务单号")
    @JsonProperty("TranID")
    private String tranId;

    @Schema(description = "券投放ID")
    @JsonProperty("PutInID")
    private long putInId;

    @Schema(description = "第三个CRM系统，是否拍照积分只使用审批功能")
    @JsonProperty("IsOnlyMark")
    private boolean isOnlyMark;

    @Schema(description = "是否第三个CRM系统")
    @JsonProperty("IsThirdCRM")
    private boolean isThirdCrm;

    @Schema(description = "是否发生升级")
    @JsonProperty("IsUp")
    private boolean isUp;

    @Schema(description = "升级之前卡等级")
    @JsonProperty("CardTypeBefore")
    private String cardTypeBefore;

    @Schema(description = "升级之后卡等级")
    @JsonProperty("CardTypeAfter")
    private String cardTypeAfter;

    @Schema(description = "提示信息")
    @JsonProperty("Message")
    private String message;

    @Schema(description = "会员卡当前卡等级ID(积分前会员等级)")
    @JsonProperty("CardTypeID")
    private long cardTypeId;

    public double getTotalBonus() {
        return totalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        this.totalBonus = totalBonus;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public double getGetBonus() {
        return getBonus;
    }

    public void setGetBonus(double getBonus) {
        this.getBonus = getBonus;
    }

    public double getBasicConsumeBonus() {
        return basicConsumeBonus;
    }

    public void setBasicConsumeBonus(double basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }

    public String getCouponRewardTitle() {
        return couponRewardTitle;
    }

    public void setCouponRewardTitle(String couponRewardTitle) {
        this.couponRewardTitle = couponRewardTitle;
    }

    public long getCouponRuleId() {
        return couponRuleId;
    }

    public void setCouponRuleId(long couponRuleId) {
        this.couponRuleId = couponRuleId;
    }

    public String getLotteryRewardTitle() {
        return lotteryRewardTitle;
    }

    public void setLotteryRewardTitle(String lotteryRewardTitle) {
        this.lotteryRewardTitle = lotteryRewardTitle;
    }

    public int getLotteryCount() {
        return lotteryCount;
    }

    public void setLotteryCount(int lotteryCount) {
        this.lotteryCount = lotteryCount;
    }

    public long getLotteryId() {
        return lotteryId;
    }

    public void setLotteryId(long lotteryId) {
        this.lotteryId = lotteryId;
    }

    public int getLotteryVersion() {
        return lotteryVersion;
    }

    public void setLotteryVersion(int lotteryVersion) {
        this.lotteryVersion = lotteryVersion;
    }

    public String getLotteryUrl() {
        return lotteryUrl;
    }

    public void setLotteryUrl(String lotteryUrl) {
        this.lotteryUrl = lotteryUrl;
    }

    public double getParkAmount() {
        return parkAmount;
    }

    public void setParkAmount(double parkAmount) {
        this.parkAmount = parkAmount;
    }

    public double getParkBonus() {
        return parkBonus;
    }

    public void setParkBonus(double parkBonus) {
        this.parkBonus = parkBonus;
    }

    public double getParkCurrentBonus() {
        return parkCurrentBonus;
    }

    public void setParkCurrentBonus(double parkCurrentBonus) {
        this.parkCurrentBonus = parkCurrentBonus;
    }

    public double getParkSurplusAmount() {
        return parkSurplusAmount;
    }

    public void setParkSurplusAmount(double parkSurplusAmount) {
        this.parkSurplusAmount = parkSurplusAmount;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public String getTranId() {
        return tranId;
    }

    public void setTranId(String tranId) {
        this.tranId = tranId;
    }

    public long getPutInId() {
        return putInId;
    }

    public void setPutInId(long putInId) {
        this.putInId = putInId;
    }

    public boolean getIsOnlyMark() {
        return isOnlyMark;
    }

    public void setIsOnlyMark(boolean isOnlyMark) {
        this.isOnlyMark = isOnlyMark;
    }

    public boolean getIsThirdCrm() {
        return isThirdCrm;
    }

    public void setIsThirdCrm(boolean isThirdCrm) {
        this.isThirdCrm = isThirdCrm;
    }

    public boolean getIsUp() {
        return isUp;
    }

    public void setIsUp(boolean isUp) {
        this.isUp = isUp;
    }

    public String getCardTypeBefore() {
        return cardTypeBefore;
    }

    public void setCardTypeBefore(String cardTypeBefore) {
        this.cardTypeBefore = cardTypeBefore;
    }

    public String getCardTypeAfter() {
        return cardTypeAfter;
    }

    public void setCardTypeAfter(String cardTypeAfter) {
        this.cardTypeAfter = cardTypeAfter;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }
}