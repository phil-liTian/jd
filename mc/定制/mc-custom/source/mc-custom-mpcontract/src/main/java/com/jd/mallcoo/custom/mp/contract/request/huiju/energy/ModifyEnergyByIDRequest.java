package com.jd.mallcoo.custom.mp.contract.request.huiju.energy;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class ModifyEnergyByIDRequest extends IdRequest {

    @ApiModelProperty(value = "能量值：正值增加、负值减少")
    private int value;

    @ApiModelProperty(value = "原因")
    private String reason;

    public int getValue() {
        return value;
    }

    public void setValue(int value) {
        this.value = value;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }
}
