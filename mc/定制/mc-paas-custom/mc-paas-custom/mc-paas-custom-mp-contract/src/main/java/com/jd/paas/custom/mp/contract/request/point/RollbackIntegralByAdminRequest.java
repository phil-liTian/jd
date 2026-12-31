package com.jd.paas.custom.mp.contract.request.point;

import com.jd.paas.custom.mp.contract.request.xadyc.IdRequest;
import io.swagger.annotations.ApiModelProperty;

public class RollbackIntegralByAdminRequest extends IdRequest {

    @ApiModelProperty(value = "撤销类型：2：整单撤销；3：部分撤销")
    private Integer refundType;

    @ApiModelProperty(value = "退回积分")
    private Double refundBonus;

    @ApiModelProperty(value = "撤销抵扣金额")
    private Double refundAmount;

    public Integer getRefundType() {
        return refundType;
    }

    public void setRefundType(Integer refundType) {
        this.refundType = refundType;
    }

    public Double getRefundBonus() {
        return refundBonus;
    }

    public void setRefundBonus(Double refundBonus) {
        this.refundBonus = refundBonus;
    }

    public Double getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(Double refundAmount) {
        this.refundAmount = refundAmount;
    }
}
