package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalTime;

/**
 * 过期提醒时间 DTO
 */
@Data
@Schema(description = "过期提醒时间")
public class MsgTimeDTO {

    @Schema(description = "提前天数")
    private int ahead;

    @Schema(description = "提醒时间")
    private LocalTime noticeTime;
}