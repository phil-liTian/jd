package com.jd.mallcoo.mp.host.mp.contract.response.yunshanfu;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 云闪付应用配置首页响应
 */
@Data
@Schema(description = "云闪付应用配置首页响应")
public class YunShanFuIndexResponse {

    @Schema(description = "是否已授权")
    private Boolean isAuthorized;

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "应用ID")
    private String appId;

    @Schema(description = "应用名称")
    private String appName;
}
