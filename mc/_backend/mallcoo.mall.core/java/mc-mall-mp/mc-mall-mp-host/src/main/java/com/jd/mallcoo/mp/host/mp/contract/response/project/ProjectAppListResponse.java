package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * APP信息配置关联列表响应
 */
@Data
@Schema(description = "APP信息配置关联列表响应")
public class ProjectAppListResponse {

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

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
