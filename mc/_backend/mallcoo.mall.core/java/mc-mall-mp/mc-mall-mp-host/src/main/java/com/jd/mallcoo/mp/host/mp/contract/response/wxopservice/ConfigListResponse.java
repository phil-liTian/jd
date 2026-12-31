package com.jd.mallcoo.mp.host.mp.contract.response.wxopservice;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 配置列表响应
 */
@Data
@Schema(description = "配置列表响应")
public class ConfigListResponse {

    @Schema(description = "配置列表")
    private List<ConfigItemDto> configList;

    @Schema(description = "总数")
    private Long total;

    /**
     * 配置项DTO
     */
    @Data
    @Schema(description = "配置项信息")
    public static class ConfigItemDto {

        @Schema(description = "配置ID")
        private Long id;

        @Schema(description = "配置键")
        private String configKey;

        @Schema(description = "配置值")
        private String configValue;

        @Schema(description = "配置描述")
        private String description;

        @Schema(description = "配置类型")
        private String configType;

        @Schema(description = "状态：0-禁用，1-启用")
        private Integer status;
    }
}
