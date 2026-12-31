package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场店铺请求
 */
@Data
@Schema(description = "商场店铺请求")
public class MallShopRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
