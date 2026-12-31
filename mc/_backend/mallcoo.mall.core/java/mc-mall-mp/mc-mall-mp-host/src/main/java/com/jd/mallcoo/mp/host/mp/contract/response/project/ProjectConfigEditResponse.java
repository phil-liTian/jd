package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团商场配置编辑响应
 */
@Data
@Schema(description = "集团商场配置编辑响应")
public class ProjectConfigEditResponse {

    @Schema(description = "项目配置信息")
    private ProjectConfigDto projectConfig;

    @Schema(description = "商场分组信息")
    private MallGroupDto mallGroup;

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

    @Schema(description = "子集团列表")
    private List<MallSubGroupDto> mallSubGroupList;

    /**
     * 项目配置DTO
     */
    @Data
    @Schema(description = "项目配置信息")
    public static class ProjectConfigDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "商场ID")
        private Long mallId;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "配置JSON")
        private String configJson;
    }

    /**
     * 商场分组DTO
     */
    @Data
    @Schema(description = "商场分组信息")
    public static class MallGroupDto {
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

    /**
     * 子集团DTO
     */
    @Data
    @Schema(description = "子集团信息")
    public static class MallSubGroupDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "父级ID")
        private Long parentId;
    }
}
