package com.jd.mallcoo.mp.common.client.shoppingmall.dto.response;

import lombok.Data;

/**
 * 商品响应
 * 对应 C#: ShoppingProductListResponse
 */
@Data
public class ShoppingProductResponse {

    /**
     * 商品ID
     */
    private Long productID;

    /**
     * 商品名称
     */
    private String productName;

    /**
     * 商品图片
     */
    private String productImage;

    /**
     * 价格
     */
    private Double price;

    /**
     * 库存
     */
    private Integer stock;

    /**
     * 状态
     */
    private Integer status;
}
