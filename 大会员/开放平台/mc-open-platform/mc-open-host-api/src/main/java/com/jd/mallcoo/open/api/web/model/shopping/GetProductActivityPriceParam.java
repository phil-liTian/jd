package com.jd.mallcoo.open.api.web.model.shopping;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 获取商品活动价格参数
 */
@Data
public class GetProductActivityPriceParam {
    /**
     * 商品ID列表
     */
    @JsonProperty("ProductIds")
    private List<Long> productIds = new ArrayList<>();
}
