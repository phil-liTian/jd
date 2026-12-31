package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 电商聚合分类返回实体
 */
@Data
@Schema(description = "电商聚合分类返回实体")
public class ShoppingMallClassifyModel {

    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private String id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;
}
