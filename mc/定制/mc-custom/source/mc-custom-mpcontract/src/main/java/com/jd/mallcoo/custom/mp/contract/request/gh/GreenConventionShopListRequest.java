package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-11-18
 */
public class GreenConventionShopListRequest extends BasePageRequest {
    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }
}
