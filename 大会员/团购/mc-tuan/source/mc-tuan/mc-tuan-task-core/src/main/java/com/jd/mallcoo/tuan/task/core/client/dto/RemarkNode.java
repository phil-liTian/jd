package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 备用字段
 */
@Data
public class RemarkNode {

    /**
     * 原始字段名
     */
    @Schema(description = "原始字段名")
    @JsonProperty("OriginalName")
    private String originalName;

    /**
     * 原始字段值
     */
    @Schema(description = "原始字段值")
    @JsonProperty("OriginalValue")
    private String originalValue;

    /**
     * 描述字段名
     */
    @Schema(description = "描述字段名")
    @JsonProperty("DescName")
    private String descName;

    /**
     * 描述字段值
     */
    @Schema(description = "描述字段值")
    @JsonProperty("DescValue")
    private String descValue;
}
