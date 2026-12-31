package com.jd.mallcoo.open.api.web.client.promotion.request;

import lombok.Data;

/**
 * 获取商户活动列表请求
 */
@Data
public class GetActListRequest {
    /**
     * 商户ID
     */
    private Long id;

    /**
     * 商场ID
     */
    private Long mallID;
}