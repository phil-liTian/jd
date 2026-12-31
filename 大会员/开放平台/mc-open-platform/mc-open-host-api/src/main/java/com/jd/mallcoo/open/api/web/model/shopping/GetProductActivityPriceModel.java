package com.jd.mallcoo.open.api.web.model.shopping;

import lombok.Data;

import java.util.List;

/**
 * 商品活动价格模型
 */
@Data
public class GetProductActivityPriceModel {
    /**
     * 商品ID
     */
    private Long productId;

    /**
     * 价格列表
     */
    private List<ProductPriceModel> priceList;

    /**
     * 参与的活动类型列表
     */
    private List<Integer> joinTypeList;
}
