package com.jd.mallcoo.custom.contract.request.xingheCZK;

import io.swagger.annotations.ApiModelProperty;

public class GetPurchaseCardDeductionRequest extends GetPurchaseCardDetailRequest {
    @ApiModelProperty(value = "购卡数量")
    private long num;

    public long getNum() {
        return num;
    }

    public void setNum(long num) {
        this.num = num;
    }
}
