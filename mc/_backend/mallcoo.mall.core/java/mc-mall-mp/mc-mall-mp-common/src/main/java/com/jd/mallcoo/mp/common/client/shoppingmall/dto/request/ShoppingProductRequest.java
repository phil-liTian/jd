package com.jd.mallcoo.mp.common.client.shoppingmall.dto.request;

import lombok.Data;

/**
 * 商品列表请求
 * 对应 C#: ShoppingProductListRequest
 */
@Data
public class ShoppingProductRequest {

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 页码
     */
    private Integer pageIndex;

    /**
     * 每页数量
     */
    private Integer pageSize;

    /**
     * 渠道ID
     */
    private Long productChannelId;

    /**
     * 关键字
     */
    private String keyword;

    /**
     * 商户ID
     */
    private Long shopID;

    /**
     * Token
     */
    private String token;
}
