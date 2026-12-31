package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 产品模块DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "产品模块")
public class ProductModuleDTO {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("ModuleCode")
    @Schema(description = "模块编码")
    private String moduleCode;

    @JsonProperty("ModuleName")
    @Schema(description = "模块名称")
    private String moduleName;

    @JsonProperty("ParentID")
    @Schema(description = "父级")
    private Long parentID;

    @JsonProperty("VersionName")
    @Schema(description = "版本名称")
    private String versionName;

    @JsonProperty("ModelUrl")
    @Schema(description = "模块URL")
    private String modelUrl;

    @JsonProperty("LiteAppPluginVersion")
    @Schema(description = "小程序插件版本")
    private String liteAppPluginVersion;

    @JsonProperty("LiteAppPluginAppID")
    @Schema(description = "小程序插件AppID")
    private String liteAppPluginAppID;

    @JsonProperty("LiteAppPluginUrl")
    @Schema(description = "小程序插件URL")
    private String liteAppPluginUrl;
}
