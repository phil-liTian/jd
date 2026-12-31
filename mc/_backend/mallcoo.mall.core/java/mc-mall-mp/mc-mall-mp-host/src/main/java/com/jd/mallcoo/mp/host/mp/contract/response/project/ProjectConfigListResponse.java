package com.jd.mallcoo.mp.host.mp.contract.response.project;

import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 集团商场配置列表响应
 */
@Data
@Schema(description = "集团商场配置列表响应")
public class ProjectConfigListResponse {

    @Schema(description = "商场列表")
    private List<Mall> mallList;

    /**
     * 商场简单信息DTO
     */
    @Data
    @Schema(description = "商场简单信息")
    public static class MallSimpleDto {
        @Schema(description = "商场ID")
        private Long id;

        @Schema(description = "商场名称")
        private String name;
    }
}
