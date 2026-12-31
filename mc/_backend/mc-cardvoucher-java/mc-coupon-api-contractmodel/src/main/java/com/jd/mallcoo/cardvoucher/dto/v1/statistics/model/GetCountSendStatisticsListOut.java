package com.jd.mallcoo.cardvoucher.dto.v1.statistics.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券发放统计明细（分页，每日发放明细） 实体
 */
@Data
@Schema(description = "券发放统计明细（分页，每日发放明细） 实体")
public class GetCountSendStatisticsListOut {

    /**
     * 日期
     */
    @JsonProperty("Date")
    @Schema(description = "日期")
    private LocalDateTime date;

    /**
     * 发放数量
     */
    @JsonProperty("Count")
    @Schema(description = "发放数量")
    private Long count;
}
