package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 备用字段
 */
@Data
public class RemarkNodeShowOut {

    /**
     * 原始字段名
     */
    @JsonProperty("OriginalName")
    @Schema(description = "原始字段名")
    private String originalName;

    /**
     * 原始字段值
     */
    @JsonProperty("OriginalValue")
    @Schema(description = "原始字段值")
    private String originalValue;

    /**
     * 描述字段名
     */
    @JsonProperty("DescName")
    @Schema(description = "描述字段名")
    private String descName;

    /**
     * 描述字段值
     */
    @JsonProperty("DescValue")
    @Schema(description = "描述字段值")
    private String descValue;

    /**
     * 是否展示在页面上（true：展示，false：展示）
     */
    @JsonProperty("IsShowOnPage")
    @Schema(description = "是否展示在页面上（true：展示，false：展示）")
    private Boolean isShowOnPage;
}
