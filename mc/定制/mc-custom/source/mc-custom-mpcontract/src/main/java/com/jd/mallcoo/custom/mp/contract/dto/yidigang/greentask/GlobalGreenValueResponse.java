package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class GlobalGreenValueResponse extends BaseDto {


    /**
     * 绿意值兑换价格比例
     * 如500表示500绿意值兑换1元(RMB)
     */
    private Double amountRatios;
    /**
     * 绿意值兑换积分比例
     * 如500表示500绿意值兑换1积分
     */
    private Integer bounsRatios;

    /**
     * 至少多少绿意值可以兑换
     */
    private Long leastGreenValue;

    /**
     * 每人每天最对兑换积分值
     */
    private Double maxBounsDay;

    /**
     * 每天最多兑换次数
     */
    private Integer maxTimesDay;

    /**
     * 勋章id
     */
    private Long medalId;
    /**
     * 勋章名称
     */
    private Long medalName;
    /**
     * 每日完成5个任务赠送绿意值
     */
    private Integer taskFDayGreenValue;
    /**
     * 未领取的绿意值保留天数
     */
    private Integer daysLapsed;

    public Double getAmountRatios() {
        return amountRatios;
    }

    public void setAmountRatios(Double amountRatios) {
        this.amountRatios = amountRatios;
    }

    public Integer getBounsRatios() {
        return bounsRatios;
    }

    public void setBounsRatios(Integer bounsRatios) {
        this.bounsRatios = bounsRatios;
    }

    public Long getLeastGreenValue() {
        return leastGreenValue;
    }

    public void setLeastGreenValue(Long leastGreenValue) {
        this.leastGreenValue = leastGreenValue;
    }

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

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public Long getMedalName() {
        return medalName;
    }

    public void setMedalName(Long medalName) {
        this.medalName = medalName;
    }

    public Integer getTaskFDayGreenValue() {
        return taskFDayGreenValue;
    }

    public void setTaskFDayGreenValue(Integer taskFDayGreenValue) {
        this.taskFDayGreenValue = taskFDayGreenValue;
    }

    public Integer getDaysLapsed() {
        return daysLapsed;
    }

    public void setDaysLapsed(Integer daysLapsed) {
        this.daysLapsed = daysLapsed;
    }
}
