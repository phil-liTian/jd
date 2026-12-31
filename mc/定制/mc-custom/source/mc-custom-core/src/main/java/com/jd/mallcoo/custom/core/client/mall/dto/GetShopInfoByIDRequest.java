package com.jd.mallcoo.custom.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-10
 */
public class GetShopInfoByIDRequest {
    /**
     * 商户id
     */
    @JsonProperty("ShopID")
    private long shopId;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }
}
