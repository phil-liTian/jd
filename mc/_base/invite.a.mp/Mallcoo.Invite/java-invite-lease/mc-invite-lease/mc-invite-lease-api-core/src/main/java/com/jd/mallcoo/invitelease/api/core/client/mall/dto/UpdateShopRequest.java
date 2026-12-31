package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

public class UpdateShopRequest extends AddShopRequest{

    private Long shopId;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
}
