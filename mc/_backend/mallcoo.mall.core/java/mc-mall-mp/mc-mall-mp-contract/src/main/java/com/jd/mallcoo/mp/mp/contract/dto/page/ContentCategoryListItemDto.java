package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 内容分类列表项DTO
 */
@Data
@Schema(description = "内容分类列表项")
public class ContentCategoryListItemDto {

    @Schema(description = "分类ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "分类名称")
    @JsonProperty("Title")
    private String name;

    @Schema(description = "父级ID")
    @JsonProperty("ParentID")
    private Long parentId;

    @Schema(description = "排序")
    @JsonProperty("Sort")
    private Integer sort;

    @Schema(description = "层级")
    @JsonProperty("Level")
    private Integer level;
}
