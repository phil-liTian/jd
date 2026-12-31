package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * APP信息配置关联列表视图响应
 */
@Data
@Schema(description = "APP信息配置关联列表视图响应")
public class ProjectAppListViewResponse {

    @Schema(description = "列表数据")
    private List<ProjectAppDto> list;

    @Schema(description = "商场字典")
    private Map<Long, String> mallDic;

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

        @Schema(description = "状态")
        private Integer status;
    }
}
