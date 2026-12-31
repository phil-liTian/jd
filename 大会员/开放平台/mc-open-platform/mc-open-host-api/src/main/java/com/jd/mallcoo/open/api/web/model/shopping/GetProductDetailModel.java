package com.jd.mallcoo.open.api.web.model.shopping;

import lombok.Data;

/**
 * 商品详情模型
 */
@Data
public class GetProductDetailModel {
    /**
     * 商品ID
     */
    private Long id;

    /**
     * 商品名称
     */
    private String name;

    /**
     * 商品编码
     */
    private String code;

    /**
     * 市场价
     */
    private Double marketPrice;

    /**
     * 总价(积分+现金)
     */
    private Double sumPrice;

    /**
     * 现金价
     */
    private Double price;

    /**
     * 积分
     */
    private Double bonus;

    /**
     * 商品图片
     */
    private String photo;

    /**
     * 属性值ID列表
     */
    private String propertyValueIds;

    /**
     * 属性值名称列表
     */
    private String propertyValueNames;

    /**
     * SKU编码
     */
    private String skuCode;

    /**
     * 是否有库存
     */
    private Boolean haveStock;

    /**
     * 商品描述
     */
    private String desc;
}
