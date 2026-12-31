package com.jd.mallcoo.custom.mpcore.client.mall.dto;

public class UpdateShopRequest extends AddShopRequest{

    private Long shopId;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
}
