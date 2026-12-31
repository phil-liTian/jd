package com.jd.mallcoo.mp.host.mp.contract.request.wxopservice;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设置配置请求
 */
@Data
@Schema(description = "设置配置请求")
public class SetConfigRequest {

    @Schema(description = "配置键")
    private String configKey;

    @Schema(description = "配置值")
    private String configValue;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "配置类型")
    private String configType;
}
