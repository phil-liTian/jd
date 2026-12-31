package com.jd.mallcoo.cardvoucher.contract.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalTime;

/**
 * 每日可用时段
 */
@Data
@Schema(description = "每日可用时段")
public class DailyPartTime implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 星期(存储：1 [代表周一]，2 [代表周二]...)
     */
    @JsonProperty("Week")
    @Schema(description = "星期(存储：1 [代表周一]，2 [代表周二]...)")
    private Integer week;

    /**
     * 适用时段[开始]
     */
    @JsonProperty("TimeBegin")
    @Schema(description = "适用时段[开始]")
    private LocalTime timeBegin;

    /**
     * 适用时段[结束]
     */
    @JsonProperty("TimeEnd")
    @Schema(description = "适用时段[结束]")
    private LocalTime timeEnd;
}
