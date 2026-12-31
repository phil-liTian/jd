package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 返回值
 */
@Data
@Schema(description = "商场简单视图模型")
public class MallSimpleViewModel {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;
}
