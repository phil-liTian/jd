package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class CheckShoppingCardPaymentsRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "商户ID")
    private long shopID;

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }
}
