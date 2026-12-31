package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * APP信息配置关联编辑响应
 */
@Data
@Schema(description = "APP信息配置关联编辑响应")
public class ProjectAppEditResponse {

    @Schema(description = "项目APP信息")
    private ProjectAppDto projectApp;

    @Schema(description = "项目配置列表")
    private List<ProjectConfigSimpleDto> projectConfigList;

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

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

        @Schema(description = "商场ID")
        private Long mallId;
    }

    /**
     * 项目配置简单信息DTO
     */
    @Data
    @Schema(description = "项目配置简单信息")
    public static class ProjectConfigSimpleDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }

    /**
     * 商场简单信息DTO
     */
    @Data
    @Schema(description = "商场简单信息")
    public static class MallSimpleDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;
    }
}
