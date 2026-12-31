package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 系统功能分类VM
 */
@Data
@Schema(description = "系统功能分类VM")
public class SysfuncCategoryVM {

    /**
     * 分类ID
     */
    @JsonProperty("ID")
    @Schema(description = "分类ID")
    private String id;

    /**
     * 分类名称
     */
    @JsonProperty("Name")
    @Schema(description = "分类名称")
    private String name;

    /**
     * 级别：从1开始
     */
    @JsonProperty("Level")
    @Schema(description = "级别：从1开始")
    private Integer level;

    /**
     * 父级分类的ID，用于多级分类
     */
    @JsonProperty("ParentID")
    @Schema(description = "父级分类的ID，用于多级分类")
    private String parentID;
}
