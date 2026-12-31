package com.jd.mallcoo.pojo.entity;

import java.time.LocalTime;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 每日可用时段【时分秒】
 */
public class DailyPartTime {
    /**
     * 星期(存储：1 [代表周一]，2 [代表周二]...)
     */
    @Field("Week")
    private int week;

    /**
     * 适用时段[开始]
     */
    @Field("TimeBegin")
    private String timeBegin;

    /**
     * 适用时段[结束]
     */
    @Field("TimeEnd")
    private String timeEnd;

    public int getWeek() {
        return this.week;
    }

    public void setWeek(int week) {
        this.week = week;
    }

    public String getTimeBegin() {
        return this.timeBegin;
    }

    public void setTimeBegin(String timeBegin) {
        this.timeBegin = timeBegin;
    }

    public String getTimeEnd() {
        return this.timeEnd;
    }

    public void setTimeEnd(String timeEnd) {
        this.timeEnd = timeEnd;
    }
}
