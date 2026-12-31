package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-11-14
 */
public class UpdateShopStatusRequest extends BaseMallIDRequest {

    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private  String shopCode;
    /**
     * 0:停⽤
     * 1:启⽤
     */
    @JsonProperty("Status")
    private int status;

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
