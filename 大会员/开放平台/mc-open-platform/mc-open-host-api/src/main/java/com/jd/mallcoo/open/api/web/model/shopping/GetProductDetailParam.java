package com.jd.mallcoo.open.api.web.model.shopping;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取商品详情参数
 */
@Data
public class GetProductDetailParam {
    /**
     * 商品ID
     */
    @JsonProperty("ProductID")
    private Long productID;
}
