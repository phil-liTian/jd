package com.jd.mallcoo.custom.contract.request.xidigang;


import io.swagger.annotations.ApiModelProperty;

public class GetSettlementDetailRequest extends GetOABaseRequest {

    @ApiModelProperty(value = "结算单ID")
    private long settlementId;

    @ApiModelProperty(value = "商户ID")
    private long shopId;

    public long getSettlementId() {
        return settlementId;
    }

    public void setSettlementId(long settlementId) {
        this.settlementId = settlementId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

}
