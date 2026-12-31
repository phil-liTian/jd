package com.jd.mallcoo.custom.mp.contract.request.jlcf;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
public class ShopInfoExtPageRequest extends BasePageRequest {

    /**
     * 商户Id
     */
    @JsonProperty("ShopID")
    private Long shopId;
    /**
     * 商户Code
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
}
