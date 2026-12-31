package com.jd.mallcoo.custom.contract.dto.comm;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-02-24
 */

public class ShopPointConfigRequest extends BaseMallIDRequest {

    /**
     * 商户ID
     */
    @JsonProperty("ShopId")
    private long shopId;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }
}
