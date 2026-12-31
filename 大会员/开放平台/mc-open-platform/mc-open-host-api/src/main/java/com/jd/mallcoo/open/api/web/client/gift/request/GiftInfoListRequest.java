package com.jd.mallcoo.open.api.web.client.gift.request;

import lombok.Data;

/**
 * 礼品列表请求
 */
@Data
public class GiftInfoListRequest {
    private Long mallID;
    private Long categoryID;
    private Integer pageIndex;
    private Integer pageSize;
}