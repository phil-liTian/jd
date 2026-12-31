package com.jd.mallcoo.open.api.web.client.shopping.response;

import lombok.Data;

import java.math.BigDecimal;

/**
 * 商品详情DTO (API返回)
 */
@Data
public class ProductDTO {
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
     * 市场价(划线价)
     */
    private BigDecimal marketPrice;

    /**
     * 销售价
     */
    private BigDecimal sumPrice;

    /**
     * 需支付金额
     */
    private BigDecimal price;

    /**
     * 需支付积分
     */
    private BigDecimal bonus;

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