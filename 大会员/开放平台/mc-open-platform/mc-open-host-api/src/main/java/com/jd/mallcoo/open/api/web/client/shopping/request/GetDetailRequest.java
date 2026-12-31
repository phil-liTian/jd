package com.jd.mallcoo.open.api.web.client.shopping.request;

import lombok.Data;

/**
 * 获取商品详情请求
 */
@Data
public class GetDetailRequest {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 商品ID
     */
    private Long productId;
}