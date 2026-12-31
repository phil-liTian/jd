package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 备用字段
 */
@Data
@Schema(description = "备用字段")
public class Remark_Node implements Serializable {

    private static final long serialVersionUID = 1L;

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
}
