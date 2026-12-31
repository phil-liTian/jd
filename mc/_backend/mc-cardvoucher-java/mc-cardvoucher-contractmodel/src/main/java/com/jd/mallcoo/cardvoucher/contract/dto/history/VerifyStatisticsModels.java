package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 核销统计返回结果
 */
@Data
@Schema(description = "核销统计返回结果")
public class VerifyStatisticsModels {

    /**
     * 今日核销数量
     */
    @JsonProperty("DailyCount")
    @Schema(description = "今日核销数量")
    private Long dailyCount;

    /**
     * 累计核销数量
     */
    @JsonProperty("TotalCount")
    @Schema(description = "累计核销数量")
    private Long totalCount;
}
