package com.jd.mallcoo.mp.host.mp.contract.request.yunshanfu;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 云闪付应用配置编辑请求
 */
@Data
@Schema(description = "云闪付应用配置编辑请求")
public class YunShanFuDoEditRequest {

    @Schema(description = "配置数据")
    private AppConfigModel model;

    /**
     * 应用配置模型（内部类）
     */
    @Data
    @Schema(description = "应用配置模型")
    public static class AppConfigModel {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "应用ID")
        private String appId;

        @Schema(description = "应用名称")
        private String appName;
    }
}
