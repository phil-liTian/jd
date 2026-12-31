package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalTime;

/**
 * 每日可用时段 DTO
 */
@Data
@Schema(description = "每日可用时段")
public class DailyPartTimeDTO {

    @Schema(description = "星期(1=周一, 2=周二...)")
    private int week;

    @Schema(description = "适用时段[开始]")
    private LocalTime timeBegin;

    @Schema(description = "适用时段[结束]")
    private LocalTime timeEnd;
}