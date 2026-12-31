package com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券核销统计数量（分页，每日/每月 数量统计） 实体
 */
@Data
public class GetCountUseStatisticsListOut {

    /**
     * 所属日期（每日：yyyy-MM-dd，每月：yyyy-MM）
     */
    @JsonProperty("DateString")
    @Schema(description = "所属日期（每日：yyyy-MM-dd，每月：yyyy-MM）")
    private String dateString;

    /**
     * 核销量
     */
    @JsonProperty("VeriCount")
    @Schema(description = "核销量")
    private Long veriCount;
}
