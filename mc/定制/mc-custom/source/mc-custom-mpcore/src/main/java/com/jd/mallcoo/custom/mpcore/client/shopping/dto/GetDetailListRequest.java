package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetDetailListRequest {
    public GetDetailListRequest() {
    }

    public GetDetailListRequest(long mallId, List<Long> productIdList) {
        MallId = mallId;
        ProductIdList = productIdList;
    }

    /**
     * 商场Id
     */
    public long MallId ;

    /**
     * 商品Id
     */
    public List<Long> ProductIdList;
}