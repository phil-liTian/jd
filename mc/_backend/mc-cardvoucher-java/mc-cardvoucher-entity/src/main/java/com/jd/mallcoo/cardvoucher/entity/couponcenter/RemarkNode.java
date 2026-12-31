package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 备用字段
 */
@Data
public class RemarkNode {

    /**
     * 原始字段名
     */
    @JsonProperty("OriginalName")
    private String originalName;

    /**
     * 原始字段值
     */
    @JsonProperty("OriginalValue")
    private String originalValue;

    /**
     * 描述字段名
     */
    @JsonProperty("DescName")
    private String descName;

    /**
     * 描述字段值
     */
    @JsonProperty("DescValue")
    private String descValue;
}