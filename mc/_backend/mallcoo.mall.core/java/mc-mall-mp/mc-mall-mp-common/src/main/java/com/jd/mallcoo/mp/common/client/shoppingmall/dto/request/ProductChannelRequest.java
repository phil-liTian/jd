package com.jd.mallcoo.mp.common.client.shoppingmall.dto.request;

import lombok.Data;

/**
 * 商品库请求
 * 对应 C#: ProductChannelRequest
 */
@Data
public class ProductChannelRequest {

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * Token
     */
    private String token;
}
