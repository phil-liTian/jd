package com.jd.mallcoo.custom.core.client.tuan.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 */
public  class GetShopTuanListRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 店铺ID
     */
    @JsonProperty("ShopID")
    private long shopId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }
}
