package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * APP版本配置列表响应
 */
@Data
@Schema(description = "APP版本配置列表响应")
public class AppVersionListResponse {

    @Schema(description = "数据源字典")
    private List<DataSourceDto> dataSourceDict;

    /**
     * 数据源DTO
     */
    @Data
    @Schema(description = "数据源信息")
    public static class DataSourceDto {
        @Schema(description = "值")
        private Integer value;

        @Schema(description = "标签")
        private String label;
    }
}
