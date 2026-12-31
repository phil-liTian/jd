package com.jd.mallcoo.open.api.web.client.shopping.request;

import lombok.Data;

/**
 * 获取微信小程序太阳码请求
 */
@Data
public class GetWxShortCodeRequest {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 商品ID
     */
    private Long productId;

    /**
     * 微信小程序AppID
     */
    private String appId;

    /**
     * 渠道编码
     */
    private String channelCode;

    /**
     * 属性值ID列表
     */
    private String propertyValueIds;
}