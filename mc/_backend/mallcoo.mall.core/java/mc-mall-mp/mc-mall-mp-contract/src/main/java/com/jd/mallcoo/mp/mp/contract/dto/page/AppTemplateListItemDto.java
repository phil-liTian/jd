package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 应用模板列表项DTO
 */
@Data
@Schema(description = "应用模板列表项")
public class AppTemplateListItemDto {

    @Schema(description = "模板ID")
    @JsonProperty("Id")
    private Long id;

    @Schema(description = "模板名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "排序")
    @JsonProperty("Rank")
    private Integer rank;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;
}
