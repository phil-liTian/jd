package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalTime;

/**
 * 每日可用时段
 */
@Data
public class DailyPartTime {

    /**
     * 星期(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("Week")
    private int week;

    /**
     * 适用时段[开始]
     */
    @JsonProperty("TimeBegin")
    private LocalTime timeBegin;

    /**
     * 适用时段[结束]
     */
    @JsonProperty("TimeEnd")
    private LocalTime timeEnd;
}