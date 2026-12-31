package com.jd.mallcoo.custom.mpcore.client.hui.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-05
 */
public  class RewardPlan {
    /**
     * 自增主键
     */
    @JsonProperty("ID")
    private long id ;

    /**
     * 起始日期
     */
    @JsonProperty("StartDay")
    private int startDay;

    /**
     * 截止日期
     */
    @JsonProperty("EndDay")
    private int endDay ;

    /**
     * 券ID
     */
    @JsonProperty("CardVoucherID")
    private long cardVoucherID ;

    /**
     * 卡券类型ID
     */
    @JsonProperty("CardVoucherTypeID")
    private int cardVoucherTypeID ;
    /**
     * 投放量
     */
    @JsonProperty("UseNumber")
    private long useNumber;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    private boolean hasEDMaxGetInfinite;

    /**
     * 每日上限
     */
    @JsonProperty("PerDayLimite")
    private long perDayLimite;

    /**
     * 每日剩余上限
     */
    @JsonProperty("BalancePerDayLimite")
    private long balancePerDayLimite;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    private boolean hasEPMaxGetInfinite;

    /**
     * 每人至多领取
     */
    @JsonProperty("PerLimit")
    private long perLimit;

    /**
     * 奖励值（积分）
     */
    @JsonProperty("Points")
    private Double points;

    /**
     * 每位用户领取限制
     */
    @JsonProperty("GetLimit")
    private long getLimit;

    /**
     * 奖励类型
     */
    @JsonProperty("RewardType")
    private int rewardType;

    /**
     * 卡券系统投放量ID
     */
    @JsonProperty("RefID")
    private long refId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getStartDay() {
        return startDay;
    }

    public void setStartDay(int startDay) {
        this.startDay = startDay;
    }

    public int getEndDay() {
        return endDay;
    }

    public void setEndDay(int endDay) {
        this.endDay = endDay;
    }

    public long getCardVoucherID() {
        return cardVoucherID;
    }

    public void setCardVoucherID(long cardVoucherID) {
        this.cardVoucherID = cardVoucherID;
    }

    public int getCardVoucherTypeID() {
        return cardVoucherTypeID;
    }

    public void setCardVoucherTypeID(int cardVoucherTypeID) {
        this.cardVoucherTypeID = cardVoucherTypeID;
    }

    public long getUseNumber() {
        return useNumber;
    }

    public void setUseNumber(long useNumber) {
        this.useNumber = useNumber;
    }

    public boolean isHasEDMaxGetInfinite() {
        return hasEDMaxGetInfinite;
    }

    public void setHasEDMaxGetInfinite(boolean hasEDMaxGetInfinite) {
        this.hasEDMaxGetInfinite = hasEDMaxGetInfinite;
    }

    public long getPerDayLimite() {
        return perDayLimite;
    }

    public void setPerDayLimite(long perDayLimite) {
        this.perDayLimite = perDayLimite;
    }

    public long getBalancePerDayLimite() {
        return balancePerDayLimite;
    }

    public void setBalancePerDayLimite(long balancePerDayLimite) {
        this.balancePerDayLimite = balancePerDayLimite;
    }

    public boolean isHasEPMaxGetInfinite() {
        return hasEPMaxGetInfinite;
    }

    public void setHasEPMaxGetInfinite(boolean hasEPMaxGetInfinite) {
        this.hasEPMaxGetInfinite = hasEPMaxGetInfinite;
    }

    public long getPerLimit() {
        return perLimit;
    }

    public void setPerLimit(long perLimit) {
        this.perLimit = perLimit;
    }

    public Double getPoints() {
        return points;
    }

    public void setPoints(Double points) {
        this.points = points;
    }

    public long getGetLimit() {
        return getLimit;
    }

    public void setGetLimit(long getLimit) {
        this.getLimit = getLimit;
    }

    public int getRewardType() {
        return rewardType;
    }

    public void setRewardType(int rewardType) {
        this.rewardType = rewardType;
    }

    public long getRefId() {
        return refId;
    }

    public void setRefId(long refId) {
        this.refId = refId;
    }
}
