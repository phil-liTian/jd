package com.jd.mallcoo.tuan.mp.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.Arrays;

@Schema(description = "限购参数DTO")
public class BuyLimitParam {

    @Schema(description = "全局限购")
    @JsonProperty("GeneralBuyLimit")
    private int generalBuyLimit;

    @Schema(description = "每日限购")
    @JsonProperty("DayBuyLimit")
    private int dayBuyLimit;

    @Schema(description = "每周限购")
    @JsonProperty("WeekBuyLimit")
    private int weekBuyLimit;

    @Schema(description = "每月限购")
    @JsonProperty("MonthBuyLimit")
    private int monthBuyLimit;

    @Schema(description = "单次限购")
    @JsonProperty("SingleBuyLimit")
    private int singleBuyLimit;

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