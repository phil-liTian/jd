package com.jd.mallcoo.open.api.web.client.tuan.request;

import lombok.Data;

/**
 * 获取商户团购列表请求
 */
@Data
public class GetShopTuanListRequest {
    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 店铺ID
     */
    private Long shopID;
}