package com.jd.mallcoo.mp.host.mp.contract.response.wxopservice;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 配置响应
 */
@Data
@Schema(description = "配置响应")
public class ConfigResponse {

    @Schema(description = "配置ID")
    private Long id;

    @Schema(description = "配置键")
    private String configKey;

    @Schema(description = "配置值")
    private String configValue;

    @Schema(description = "配置描述")
    private String description;

    @Schema(description = "配置类型")
    private String configType;

    @Schema(description = "状态：0-禁用，1-启用")
    private Integer status;
}
