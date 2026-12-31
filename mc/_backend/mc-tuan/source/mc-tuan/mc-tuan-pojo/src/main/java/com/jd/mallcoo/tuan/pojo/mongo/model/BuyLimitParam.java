package com.jd.mallcoo.tuan.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Arrays;

/**
 * 限购参数
 */
@Document
public class BuyLimitParam {

    /**
     * 全局限购
     */
    @Field("GeneralBuyLimit")
    private int generalBuyLimit;

    /**
     * 每日限购
     */
    @Field("DayBuyLimit")
    private int dayBuyLimit;

    /**
     * 每周限购
     */
    @Field("WeekBuyLimit")
    private int weekBuyLimit;

    /**
     * 每月限购
     */
    @Field("MonthBuyLimit")
    private int monthBuyLimit;

    /**
     * 单次限购
     */
    @Field("SingleBuyLimit")
    private int singleBuyLimit;

    /**
     * 检查是否有值
     * 这个方法放到entity里面不是很合适，后续迁移限购逻辑到自己的逻辑中或者营销活动中
     */
    public boolean isSetLimit() {
        int[] buyLimitArray = new int[]{
                this.generalBuyLimit,
                this.dayBuyLimit,
                this.weekBuyLimit,
                this.monthBuyLimit,
                this.singleBuyLimit
        };

        return Arrays.stream(buyLimitArray)
                .anyMatch(limit -> limit > 0);
    }

    public int getGeneralBuyLimit() {
        return generalBuyLimit;
    }

    public void setGeneralBuyLimit(int generalBuyLimit) {
        this.generalBuyLimit = generalBuyLimit;
    }

    public int getDayBuyLimit() {
        return dayBuyLimit;
    }

    public void setDayBuyLimit(int dayBuyLimit) {
        this.dayBuyLimit = dayBuyLimit;
    }

    public int getWeekBuyLimit() {
        return weekBuyLimit;
    }

    public void setWeekBuyLimit(int weekBuyLimit) {
        this.weekBuyLimit = weekBuyLimit;
    }

    public int getMonthBuyLimit() {
        return monthBuyLimit;
    }

    public void setMonthBuyLimit(int monthBuyLimit) {
        this.monthBuyLimit = monthBuyLimit;
    }

    public int getSingleBuyLimit() {
        return singleBuyLimit;
    }

    public void setSingleBuyLimit(int singleBuyLimit) {
        this.singleBuyLimit = singleBuyLimit;
    }
}