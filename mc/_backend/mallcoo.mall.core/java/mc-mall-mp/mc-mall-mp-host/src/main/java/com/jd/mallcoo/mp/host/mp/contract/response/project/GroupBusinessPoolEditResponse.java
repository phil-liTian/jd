package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团业务池编辑响应
 */
@Data
@Schema(description = "集团业务池编辑响应")
public class GroupBusinessPoolEditResponse {

    @Schema(description = "商场分组信息")
    private MallGroupDto mallGroup;

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

    @Schema(description = "业务池信息")
    private BusinessPoolDto businessPool;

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
     * 业务池DTO
     */
    @Data
    @Schema(description = "业务池信息")
    public static class BusinessPoolDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "集团ID")
        private Long groupId;
    }
}
