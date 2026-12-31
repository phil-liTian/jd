package com.jd.mallcoo.cardvoucher.dto.v1.statistics.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 券发放统计数量（分页，每日/每月 数量统计） 实体
 */
@Data
@Schema(description = "券发放统计数量（分页，每日/每月 数量统计） 实体")
public class GetCountSendStatisticsList_Out implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 所属日期（每日：yyyy-MM-dd，每月：yyyy-MM）
     */
    @JsonProperty("DateString")
    @Schema(description = "所属日期（每日：yyyy-MM-dd，每月：yyyy-MM）")
    private String dateString;

    /**
     * 发券量
     */
    @JsonProperty("SendCount")
    @Schema(description = "发券量")
    private Long sendCount;

    /**
     * 核销量（预留，暂为0）
     */
    @JsonProperty("VeriCount")
    @Schema(description = "核销量（预留，暂为0）")
    private Long veriCount;
}
