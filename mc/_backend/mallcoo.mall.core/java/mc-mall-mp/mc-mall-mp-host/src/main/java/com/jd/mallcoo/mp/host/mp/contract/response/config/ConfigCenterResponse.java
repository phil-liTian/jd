package com.jd.mallcoo.mp.host.mp.contract.response.config;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 配置中心响应DTO
 */
@Data
@Schema(description = "配置中心响应")
public class ConfigCenterResponse {
    
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
