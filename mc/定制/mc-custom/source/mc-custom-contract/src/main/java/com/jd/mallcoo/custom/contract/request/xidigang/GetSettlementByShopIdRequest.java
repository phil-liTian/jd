package com.jd.mallcoo.custom.contract.request.xidigang;

import io.swagger.annotations.ApiModelProperty;

public class GetSettlementByShopIdRequest extends GetOABaseRequest {

    @ApiModelProperty(value = "商户ID")
    private long shopId;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }
}
