package com.jd.mallcoo.open.api.web.model.shopping;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取商品列表参数
 */
@Data
public class GetProductListParam {
    /**
     * 分类ID
     */
    @JsonProperty("CategoryId")
    private Long categoryId;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 每页数量
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 20;
}
