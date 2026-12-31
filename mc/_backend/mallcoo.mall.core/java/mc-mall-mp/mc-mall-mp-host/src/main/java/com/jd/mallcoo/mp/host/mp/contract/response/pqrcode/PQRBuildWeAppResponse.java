package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * PQR构建页面响应
 * 对应 C#: PQRBuildWeApp返回
 */
@Data
@Schema(description = "PQR构建页面响应")
public class PQRBuildWeAppResponse {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "小程序列表")
    private List<WeAppInfo> weAppData;

    @Data
    @Schema(description = "小程序信息")
    public static class WeAppInfo {
        @JsonProperty("AppID")
        private String appId;
        @JsonProperty("Name")
        private String name;
        @JsonProperty("Version")
        private String version;
    }
}
