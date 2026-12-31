package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ParkDiscountCouponDPTModel {

    @JsonProperty("Week")
    private Integer week;

    @JsonProperty("TimeEnd")
    private String timeEnd;

    @JsonProperty("TimeBegin")
    private String timeBegin;

    public Integer getWeek() {
        return week;
    }

    public void setWeek(Integer week) {
        this.week = week;
    }

    public String getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(String timeEnd) {
        this.timeEnd = timeEnd;
    }

    public String getTimeBegin() {
        return timeBegin;
    }

    public void setTimeBegin(String timeBegin) {
        this.timeBegin = timeBegin;
    }
}
