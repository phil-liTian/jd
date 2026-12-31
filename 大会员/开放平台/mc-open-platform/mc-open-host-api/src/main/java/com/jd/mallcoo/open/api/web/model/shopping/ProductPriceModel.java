package com.jd.mallcoo.open.api.web.model.shopping;

import lombok.Data;

/**
 * 商品价格模型
 */
@Data
public class ProductPriceModel {
    /**
     * 属性值ID列表
     */
    private String propertyValueIds;

    /**
     * 总价(积分+现金)
     */
    private Double sumPrice;

    /**
     * 积分
     */
    private Double bonus;

    /**
     * 现金价
     */
    private Double price;

    /**
     * 价格类型
     */
    private Integer type;

    /**
     * 原始总价
     */
    private Double orlSumPrice;
}
