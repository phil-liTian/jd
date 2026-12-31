package com.jd.mallcoo.tuan.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

public class BuyLimitExtend {

    /**
     * 全局限购
     */
    @Field("GeneralDeducted")
    private boolean generalDeducted;

    /**
     * 每日限购
     */
    @Field("DayDeducted")
    private boolean dayDeducted;

    /**
     * 每周限购
     */
    @Field("WeekDeducted")
    private boolean weekDeducted;

    /**
     * 每月限购
     */
    @Field("MonthDeducted")
    private boolean monthDeducted;

    public boolean getGeneralDeducted() {
        return generalDeducted;
    }

    public void setGeneralDeducted(boolean generalDeducted) {
        this.generalDeducted = generalDeducted;
    }

    public boolean getDayDeducted() {
        return dayDeducted;
    }

    public void setDayDeducted(boolean dayDeducted) {
        this.dayDeducted = dayDeducted;
    }

    public boolean getWeekDeducted() {
        return weekDeducted;
    }

    public void setWeekDeducted(boolean weekDeducted) {
        this.weekDeducted = weekDeducted;
    }

    public boolean getMonthDeducted() {
        return monthDeducted;
    }

    public void setMonthDeducted(boolean monthDeducted) {
        this.monthDeducted = monthDeducted;
    }
}