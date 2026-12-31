package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

 /**
  * 物品列表视图数据模型
  */
@Data
@Schema(description = "物品列表视图数据模型")
public class ItemListViewDataModel {

    /**
     * 物品列表
     */
    @JsonProperty("DataList")
    @Schema(description = "物品列表")
    private List<Object> DataList;

    /**
     * 分页器
     */
    @JsonProperty("pager")
    @Schema(description = "分页器")
    private Object pager;

    /**
     * 排序类型
     */
    @JsonProperty("sortType")
    @Schema(description = "排序类型")
    private Integer sortType;
}