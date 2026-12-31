package com.jd.mallcoo.open.api.web.model.shop.v1.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取商家列表参数
 * Get Shop List Parameter
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetShopListParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 楼层ID
     */
    @JsonProperty("FloorID")
    private Integer floorID;

    /**
     * 街区ID
     */
    @JsonProperty("BlockID")
    private Integer blockID;

    /**
     * 一级业态ID
     */
    @JsonProperty("CommercialTypeID")
    private Integer commercialTypeID;

    /**
     * 按关键字搜索
     */
    @JsonProperty("Keyword")
    private String keyword;

    /**
     * 获取数量
     */
    @JsonProperty("Count")
    private Integer count = 20;

    /**
     * 页数
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 页大小
     */
    @JsonProperty("PageSize")
    private Integer pageSize;
}
