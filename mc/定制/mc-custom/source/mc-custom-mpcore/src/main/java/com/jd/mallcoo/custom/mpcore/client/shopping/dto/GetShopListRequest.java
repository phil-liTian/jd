package com.jd.mallcoo.custom.mpcore.client.shopping.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetShopListRequest {
    public GetShopListRequest() {
    }

    public GetShopListRequest(long mallId) {
        MallID = mallId;
    }

    public GetShopListRequest(long mallId, String shopName) {
        MallID = mallId;
        Name = shopName;
    }

    /**
     * 商场Id
     */
    public long MallID ;

    /**
     * 商品Id
     */
    public String Name;
}