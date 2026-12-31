package com.jd.mallcoo.tuan.mp.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.Duration;

/**
 * 每日可用时段
 */
public class DailyPartTime {

    @Schema(description = "星期(存储：1 [代表周一]，2 [代表周二]...)")
    @JsonProperty("Week")
    private int week;

    @Schema(description = "适用时段[开始]")
    @JsonProperty("TimeBegin")
    private String timeBegin;

    @Schema(description = "适用时段[结束]")
    @JsonProperty("TimeEnd")
    private String timeEnd;

    public int getWeek() {
        return week;
    }

    public void setWeek(int week) {
        this.week = week;
    }

    public String getTimeBegin() {
        return timeBegin;
    }

    public void setTimeBegin(String timeBegin) {
        this.timeBegin = timeBegin;
    }

    public String getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(String timeEnd) {
        this.timeEnd = timeEnd;
    }
}
