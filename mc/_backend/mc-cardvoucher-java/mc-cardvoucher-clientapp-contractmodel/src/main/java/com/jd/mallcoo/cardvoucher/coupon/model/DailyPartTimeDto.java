package com.jd.mallcoo.cardvoucher.coupon.model;



import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

import java.time.LocalTime;

/**
 * 每日可用时段
 */
@Tag(name = "每日可用时段")
public class DailyPartTimeDto {

    @Schema(description = "星期(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private int Week;

    @Schema(description = "适用时段[开始]", required = false)
    private LocalTime TimeBegin;

    @Schema(description = "适用时段[结束]", required = false)
    private LocalTime TimeEnd;

    public int getWeek() {
        return Week;
    }

    public void setWeek(int week) {
        Week = week;
    }

    public LocalTime getTimeBegin() {
        return TimeBegin;
    }

    public void setTimeBegin(LocalTime timeBegin) {
        TimeBegin = timeBegin;
    }

    public LocalTime getTimeEnd() {
        return TimeEnd;
    }

    public void setTimeEnd(LocalTime timeEnd) {
        TimeEnd = timeEnd;
    }
}
