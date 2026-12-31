package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

public class ReceiveEnergyResponse {

    @ApiModelProperty(value = "领取能量信息")
    private String energyMessage;


    @ApiModelProperty(value = "是否有弹框")
    private Boolean hasPop;

    public String getEnergyMessage() {
        return energyMessage;
    }

    public void setEnergyMessage(String energyMessage) {
        this.energyMessage = energyMessage;
    }

    public Boolean getHasPop() {
        return hasPop;
    }

    public void setHasPop(Boolean hasPop) {
        this.hasPop = hasPop;
    }
}
