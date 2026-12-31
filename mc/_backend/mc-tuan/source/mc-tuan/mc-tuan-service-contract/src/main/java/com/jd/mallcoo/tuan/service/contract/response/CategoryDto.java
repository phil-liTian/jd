package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 团购分类传输对象
 */
@Data
public class CategoryDto {

    /**
     * 编号
     */
    @Schema(description = "编号")
    @JsonProperty("Id")
    private long id;

    /**
     * 名称
     */
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 排序权重
     */
    @Schema(description = "排序权重")
    @JsonProperty("Weight")
    private int weight;
}
