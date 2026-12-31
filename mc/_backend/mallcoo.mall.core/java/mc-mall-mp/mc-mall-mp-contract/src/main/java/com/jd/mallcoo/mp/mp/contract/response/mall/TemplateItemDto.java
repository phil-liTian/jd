package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 模板项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板项")
public class TemplateItemDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private String id;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("Icon")
    @Schema(description = "图标")
    private String icon;

    @JsonProperty("Url")
    @Schema(description = "链接")
    private String url;

    @JsonProperty("Rank")
    @Schema(description = "排序")
    private Integer rank;
}
