package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 可以选择的商场数据
 */
@Data
@Schema(description = "可以选择的商场数据")
public class CanSelMallModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;
}
