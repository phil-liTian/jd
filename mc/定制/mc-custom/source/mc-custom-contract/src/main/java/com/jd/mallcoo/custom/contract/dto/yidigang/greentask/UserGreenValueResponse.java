package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

public class UserGreenValueResponse {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 当前可用的绿意值
     */
    private Long value;

    /**
     * 累计的绿意值
     */
    private Long cumulativelyValue;
    /**
     * 自然月累计的绿意值
     */
    private Long monthCumulativelyValue;

    private Integer toDayCompletionTaskTime;
    private String userName;
    private String avatar;
    private Integer bounsRatios;
    private Boolean canRedeemingPoint;

    private Integer taskFDayGreenValue;
    private Double amountRatios;


    /**
     * 每人每天最对兑换积分值
     */
    private Double maxBounsDay;

    /**
     * 每天最多兑换次数
     */
    private Integer maxTimesDay;

    public Double getMaxBounsDay() {
        return maxBounsDay;
    }

    public void setMaxBounsDay(Double maxBounsDay) {
        this.maxBounsDay = maxBounsDay;
    }

    public Integer getMaxTimesDay() {
        return maxTimesDay;
    }

    public void setMaxTimesDay(Integer maxTimesDay) {
        this.maxTimesDay = maxTimesDay;
    }

    public Double getAmountRatios() {
        return amountRatios;
    }

    public void setAmountRatios(Double amountRatios) {
        this.amountRatios = amountRatios;
    }

    public Integer getTaskFDayGreenValue() {
        return taskFDayGreenValue;
    }

    public void setTaskFDayGreenValue(Integer taskFDayGreenValue) {
        this.taskFDayGreenValue = taskFDayGreenValue;
    }

    public Boolean getCanRedeemingPoint() {
        return canRedeemingPoint;
    }

    public void setCanRedeemingPoint(Boolean canRedeemingPoint) {
        this.canRedeemingPoint = canRedeemingPoint;
    }

    public Integer getBounsRatios() {
        return bounsRatios;
    }

    public void setBounsRatios(Integer bounsRatios) {
        this.bounsRatios = bounsRatios;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public Integer getToDayCompletionTaskTime() {
        return toDayCompletionTaskTime;
    }

    public void setToDayCompletionTaskTime(Integer toDayCompletionTaskTime) {
        this.toDayCompletionTaskTime = toDayCompletionTaskTime;
    }

    public Long getMonthCumulativelyValue() {
        return monthCumulativelyValue;
    }

    public void setMonthCumulativelyValue(Long monthCumulativelyValue) {
        this.monthCumulativelyValue = monthCumulativelyValue;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getValue() {
        return value;
    }

    public void setValue(Long value) {
        this.value = value;
    }

    public Long getCumulativelyValue() {
        return cumulativelyValue;
    }

    public void setCumulativelyValue(Long cumulativelyValue) {
        this.cumulativelyValue = cumulativelyValue;
    }
}
