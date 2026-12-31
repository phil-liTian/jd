package com.jd.mallcoo.mp.mp.contract.activity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取权益设置请求
 */
@Data
@Schema(description = "获取权益设置请求")
public class GetRightsSetRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
