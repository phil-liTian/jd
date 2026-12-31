package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团项目业务池编辑V2响应
 */
@Data
@Schema(description = "集团项目业务池编辑V2响应")
public class ProjectConfigEditV2Response {

    @Schema(description = "商场分组信息")
    private MallGroupDto mallGroup;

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

        @Schema(description = "描述")
        private String description;
    }
}
