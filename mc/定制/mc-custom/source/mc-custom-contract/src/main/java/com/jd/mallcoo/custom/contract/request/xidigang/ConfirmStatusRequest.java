package com.jd.mallcoo.custom.contract.request.xidigang;


import io.swagger.annotations.ApiModelProperty;

public class ConfirmStatusRequest extends GetOABaseRequest {

    @ApiModelProperty(value = "结算单ID")
    private long settlementId;

    @ApiModelProperty(value = "商户ID")
    private long shopId;

    @ApiModelProperty(value = "备注")
    private String remark;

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

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
