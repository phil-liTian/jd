package com.jd.mallcoo.open.api.web.client.shopping.request;

import lombok.Data;

import java.util.List;

/**
 * 获取商品活动价格请求
 */
@Data
public class GetActivityPriceRequest {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 商品ID列表
     */
    private List<Long> productIds;
}