package com.jd.mallcoo.custom.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-03-11
 * 变更积分返回值
 */
public  class BonusPostModel
{
    /**
     * 升级之后卡等级
     */
    @JsonProperty("CardTypeAfter")
    private String CardTypeAfter ;
    /**
     * 升级之前卡等级
      */
    @JsonProperty("CardTypeBefore")
    private String CardTypeBefore ;
    /**
     * 是否发生升级
     */
    @JsonProperty("IsUp")
    private boolean IsUp ;
    /**
     * 是否第三个CRM系统
     */
    @JsonProperty("IsThirdCRM")
    private boolean IsThirdCRM ;
    /**
     * 第三个CRM系统，是否拍照积分只使用审批功能
     */
    @JsonProperty("IsOnlyMark")
    private boolean IsOnlyMark ;
    /**
     * 券投放ID
     */
    @JsonProperty("PutInID")
    private long PutInID ;
    /**
     * 业务单号
     */
    @JsonProperty("TranID")
    private String TranID ;
    /**
     *  奖励类型
     */
    @JsonProperty("RewardType")
    private int RewardType ;
    /**
     * 描述信息
     */
    @JsonProperty("Desc")
    private String Desc ;
    @JsonProperty("Park_SurplusAmount")
    private double Park_SurplusAmount ;
    /**
     *   提示信息
     */
    @JsonProperty("Message")
    private String Message ;
    @JsonProperty("Park_CurrentBonus")
    private double Park_CurrentBonus ;
    @JsonProperty("Park_Amount")
    private double Park_Amount ;
    /**
     * 抽奖ID
     */
    @JsonProperty("LotteryID")
    private long LotteryID ;
    /**
     * 抽奖奖励次数
     */
    @JsonProperty("LotteryCount")
    private int LotteryCount ;
    /**
     * 抽奖奖励内容
     */
    @JsonProperty("LotteryRewardTitle")
    private String LotteryRewardTitle ;
    /**
     * 券规则ID
     */
    @JsonProperty("CouponRuleID")
    private long CouponRuleID ;
    /**
     * 券奖励内容
     */
    @JsonProperty("CouponRewardTitle")
    private String CouponRewardTitle ;
    /**
     * 基础消费积分
     */
    @JsonProperty("BasicConsumeBonus")
    private double BasicConsumeBonus ;
    /**
     * 本次获取积分
     */
    @JsonProperty("GetBonus")
    private double GetBonus ;
    /**
     * 当前可用积分(异步加积分该值无效)
     */
    @JsonProperty("Bonus")
    private double Bonus ;
    /**
     * 历史总积分(异步加积分该值无效)
     */
    @JsonProperty("TotalBonus")
    private double TotalBonus ;
    @JsonProperty("Park_Bonus")
    private double Park_Bonus ;
    /**
     * 会员卡当前卡等级ID(积分前会员等级)
     */
    @JsonProperty("CardTypeID")
    private long CardTypeID ;

    public String getCardTypeAfter() {
        return CardTypeAfter;
    }

    public void setCardTypeAfter(String cardTypeAfter) {
        CardTypeAfter = cardTypeAfter;
    }

    public String getCardTypeBefore() {
        return CardTypeBefore;
    }

    public void setCardTypeBefore(String cardTypeBefore) {
        CardTypeBefore = cardTypeBefore;
    }

    public boolean isUp() {
        return IsUp;
    }

    public void setUp(boolean up) {
        IsUp = up;
    }

    public boolean isThirdCRM() {
        return IsThirdCRM;
    }

    public void setThirdCRM(boolean thirdCRM) {
        IsThirdCRM = thirdCRM;
    }

    public boolean isOnlyMark() {
        return IsOnlyMark;
    }

    public void setOnlyMark(boolean onlyMark) {
        IsOnlyMark = onlyMark;
    }

    public long getPutInID() {
        return PutInID;
    }

    public void setPutInID(long putInID) {
        PutInID = putInID;
    }

    public String getTranID() {
        return TranID;
    }

    public void setTranID(String tranID) {
        TranID = tranID;
    }

    public int getRewardType() {
        return RewardType;
    }

    public void setRewardType(int rewardType) {
        RewardType = rewardType;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public double getPark_SurplusAmount() {
        return Park_SurplusAmount;
    }

    public void setPark_SurplusAmount(double park_SurplusAmount) {
        Park_SurplusAmount = park_SurplusAmount;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    public double getPark_CurrentBonus() {
        return Park_CurrentBonus;
    }

    public void setPark_CurrentBonus(double park_CurrentBonus) {
        Park_CurrentBonus = park_CurrentBonus;
    }

    public double getPark_Amount() {
        return Park_Amount;
    }

    public void setPark_Amount(double park_Amount) {
        Park_Amount = park_Amount;
    }

    public long getLotteryID() {
        return LotteryID;
    }

    public void setLotteryID(long lotteryID) {
        LotteryID = lotteryID;
    }

    public int getLotteryCount() {
        return LotteryCount;
    }

    public void setLotteryCount(int lotteryCount) {
        LotteryCount = lotteryCount;
    }

    public String getLotteryRewardTitle() {
        return LotteryRewardTitle;
    }

    public void setLotteryRewardTitle(String lotteryRewardTitle) {
        LotteryRewardTitle = lotteryRewardTitle;
    }

    public long getCouponRuleID() {
        return CouponRuleID;
    }

    public void setCouponRuleID(long couponRuleID) {
        CouponRuleID = couponRuleID;
    }

    public String getCouponRewardTitle() {
        return CouponRewardTitle;
    }

    public void setCouponRewardTitle(String couponRewardTitle) {
        CouponRewardTitle = couponRewardTitle;
    }

    public double getBasicConsumeBonus() {
        return BasicConsumeBonus;
    }

    public void setBasicConsumeBonus(double basicConsumeBonus) {
        BasicConsumeBonus = basicConsumeBonus;
    }

    public double getGetBonus() {
        return GetBonus;
    }

    public void setGetBonus(double getBonus) {
        GetBonus = getBonus;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }

    public double getTotalBonus() {
        return TotalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        TotalBonus = totalBonus;
    }

    public double getPark_Bonus() {
        return Park_Bonus;
    }

    public void setPark_Bonus(double park_Bonus) {
        Park_Bonus = park_Bonus;
    }

    public long getCardTypeID() {
        return CardTypeID;
    }

    public void setCardTypeID(long cardTypeID) {
        CardTypeID = cardTypeID;
    }
}
