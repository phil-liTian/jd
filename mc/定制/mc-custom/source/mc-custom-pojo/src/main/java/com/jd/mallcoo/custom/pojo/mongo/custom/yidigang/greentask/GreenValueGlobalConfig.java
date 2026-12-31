package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "GreenValueGlobalConfig")
@AutoRepository
public class GreenValueGlobalConfig extends BusinessLongEntity {

    /**
     * 绿意值兑换价格比例
     * 如500表示500绿意值兑换1元(RMB)
     */
    @Field("AmountRatios")
    private Double amountRatios;

    /**
     * 绿意值兑换积分比例
     * 如500表示500绿意值兑换1积分
     */
    @Field("BounsRatios")
    private Integer bounsRatios;

    /**
     * 至少多少绿意值可以兑换
     */
    @Field("LeastGreenValue")
    private Long leastGreenValue;

    /**
     * 每人每天最对兑换积分值
     */
    @Field("MaxBounsDay")
    private Double maxBounsDay;

    /**
     * 每天最多兑换次数
     */
    @Field("MaxTimesDay")
    private Integer maxTimesDay;

    /**
     * 勋章id
     */
    @Field("MedalId")
    private Long medalId;
    /**
     * 勋章名称
     */
    @Field("MedalName")
    private String medalName;
    /**
     * 每日完成5个任务赠送绿意值
     */
    @Field("TaskFDayGreenValue")
    private Integer taskFDayGreenValue;
    /**
     * 未领取的绿意值保留天数
     */
    @Field("DaysLapsed")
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
}
