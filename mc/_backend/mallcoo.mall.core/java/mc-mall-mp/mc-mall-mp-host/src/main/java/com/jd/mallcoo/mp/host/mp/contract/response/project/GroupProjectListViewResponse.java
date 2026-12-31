package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团项目列表视图响应
 */
@Data
@Schema(description = "集团项目列表视图响应")
public class GroupProjectListViewResponse {

    @Schema(description = "项目列表")
    private List<GroupProjectDto> list;

    @Schema(description = "集团ID")
    private Long groupId;

    /**
     * 集团项目DTO
     */
    @Data
    @Schema(description = "集团项目信息")
    public static class GroupProjectDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "集团ID")
        private Long groupId;

        @Schema(description = "状态")
        private Integer status;
    }
}
