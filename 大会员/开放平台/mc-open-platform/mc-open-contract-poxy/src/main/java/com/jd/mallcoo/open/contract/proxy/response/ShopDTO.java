package com.jd.mallcoo.open.contract.proxy.response;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ShopDTO {

    @JsonProperty("id")
    private Long shopId;

    // 商家状态 删除|-1,冻结|0,正常|1
    private Integer status;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
