package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * APP配置列表视图响应
 */
@Data
@Schema(description = "APP配置列表视图响应")
public class AppInfoListViewResponse {

    @Schema(description = "列表数据")
    private List<AppInfoDto> list;

    /**
     * APP信息DTO
     */
    @Data
    @Schema(description = "APP信息")
    public static class AppInfoDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "项目APP ID")
        private Long projectAppId;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "APP ID")
        private String appId;

        @Schema(description = "状态")
        private Integer status;
    }
}
