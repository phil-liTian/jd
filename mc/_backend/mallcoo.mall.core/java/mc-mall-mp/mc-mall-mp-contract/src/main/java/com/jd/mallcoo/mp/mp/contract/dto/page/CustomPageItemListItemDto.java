package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义页面组件列表项DTO
 */
@Data
@Schema(description = "自定义页面组件列表项")
public class CustomPageItemListItemDto {

    @Schema(description = "组件ID")
    @JsonProperty("Id")
    private Long id;

    @Schema(description = "组件名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "组件类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;
}
