package com.jd.mallcoo.custom.mp.contract.request.xinghePoint;

import io.swagger.annotations.ApiModelProperty;


public class SaveIntegralDeductionMallRuleRequest extends SavePointDeductionRuleRequest {

    /// <summary>
    /// 最低订单金额
    /// </summary>
    @ApiModelProperty(value = "最低订单金额")
    private double minOrderAmount;

    public double getMinOrderAmount() {
        return minOrderAmount;
    }

    public void setMinOrderAmount(double minOrderAmount) {
        this.minOrderAmount = minOrderAmount;
    }
}
