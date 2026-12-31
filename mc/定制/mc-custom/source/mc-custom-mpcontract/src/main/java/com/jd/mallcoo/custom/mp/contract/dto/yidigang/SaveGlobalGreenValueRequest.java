package com.jd.mallcoo.custom.mp.contract.dto.yidigang;


import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveGlobalGreenValueRequest extends IdRequest {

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
    private String medalName;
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

    public String getMedalName() {
        return medalName;
    }

    public void setMedalName(String medalName) {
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

    @Override
    public String validate() {
        if(amountRatios==null||amountRatios<=0){
            return "绿意值兑换金额错误";
        }
        if(bounsRatios==null||bounsRatios<=0){
            return "绿意值兑换积分错误";
        }
        if(leastGreenValue==null||leastGreenValue<=0){
            return "兑换门槛错误";
        }
        if(maxBounsDay==null||maxBounsDay<=0){
            return "每日兑换上限错误";
        }
        if(maxTimesDay==null||maxTimesDay<=0){
            return "每日兑换次数上限错误";
        }
        if(medalId==null||medalId<=0){
            return "请选择完成任务赠送勋章";
        }
        if(taskFDayGreenValue==null||taskFDayGreenValue<=0){
            return "每日完成5个任务赠送绿意值错误";
        }
        if(daysLapsed==null||daysLapsed<=0){
            return "未领取绿意值保留天数错误";
        }

        return super.validate();
    }
}
