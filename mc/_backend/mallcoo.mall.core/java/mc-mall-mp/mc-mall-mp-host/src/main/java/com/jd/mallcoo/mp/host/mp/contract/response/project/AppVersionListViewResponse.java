package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * APP版本配置列表视图响应
 */
@Data
@Schema(description = "APP版本配置列表视图响应")
public class AppVersionListViewResponse {

    @Schema(description = "列表数据")
    private List<AppVersionDto> list;

    /**
     * APP版本DTO
     */
    @Data
    @Schema(description = "APP版本信息")
    public static class AppVersionDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "版本号")
        private String version;

        @Schema(description = "APP数据源")
        private Integer appDataSource;

        @Schema(description = "下载地址")
        private String downloadUrl;

        @Schema(description = "状态")
        private Integer status;
    }
}
