package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class TuanLabelItem {

    /**
     * 标签名称
     */
    @Schema(description = "标签名称")
    @JsonProperty("Text")
    private String text;

    /**
     * 排序
     */
    @Schema(description = "排序")
    @JsonProperty("Order")
    private Integer order;
}
