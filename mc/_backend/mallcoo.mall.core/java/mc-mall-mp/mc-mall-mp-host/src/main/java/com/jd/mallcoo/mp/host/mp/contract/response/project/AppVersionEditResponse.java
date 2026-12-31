package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * APP版本配置编辑响应
 */
@Data
@Schema(description = "APP版本配置编辑响应")
public class AppVersionEditResponse {

    @Schema(description = "APP版本信息")
    private AppVersionDto appVersion;

    @Schema(description = "APP信息列表")
    private List<AppInfoSimpleDto> appInfoList;

    @Schema(description = "项目APP列表")
    private List<ProjectAppDto> projectAppList;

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

        @Schema(description = "更新说明")
        private String updateDesc;
    }

    /**
     * APP简单信息DTO
     */
    @Data
    @Schema(description = "APP简单信息")
    public static class AppInfoSimpleDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 项目APP DTO
     */
    @Data
    @Schema(description = "项目APP信息")
    public static class ProjectAppDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }
}
