package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 集团商场配置列表视图响应
 */
@Data
@Schema(description = "集团商场配置列表视图响应")
public class ProjectConfigListViewResponse {

    @Schema(description = "配置列表")
    private List<ProjectConfigDto> list;

    @Schema(description = "商场字典")
    private Map<Long, String> mallDic;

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

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;
    }
}
