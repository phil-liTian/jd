package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;

/**
 * 每日可用时段
 */
@ApiModel("每日可用时段")
public class DailyPartTimeDto {

    @ApiModelProperty(value = "星期(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private int Week;

    @ApiModelProperty(value = "适用时段[开始]", required = false)
    private LocalTime TimeBegin;

    @ApiModelProperty(value = "适用时段[结束]", required = false)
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
