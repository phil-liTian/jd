package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * APP配置编辑响应
 */
@Data
@Schema(description = "APP配置编辑响应")
public class AppInfoEditResponse {

    @Schema(description = "APP信息")
    private AppInfoDto appInfo;

    @Schema(description = "项目APP列表")
    private List<ProjectAppDto> projectAppList;

    /**
     * APP信息DTO
     */
    @Data
    @Schema(description = "APP信息")
    public static class AppInfoDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "APP ID")
        private String appId;

        @Schema(description = "密钥")
        private String appSecret;
    }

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
    }
}
