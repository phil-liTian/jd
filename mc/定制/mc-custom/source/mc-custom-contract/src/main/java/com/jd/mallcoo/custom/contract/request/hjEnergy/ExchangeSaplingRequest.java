package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ExchangeSaplingRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "能量值")
    private long energyValue;

    public long getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(long energyValue) {
        this.energyValue = energyValue;
    }
}
