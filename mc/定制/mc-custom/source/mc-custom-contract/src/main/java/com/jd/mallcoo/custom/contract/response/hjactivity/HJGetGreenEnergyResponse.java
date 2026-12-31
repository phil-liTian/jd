package com.jd.mallcoo.custom.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class HJGetGreenEnergyResponse {
    /**
     * ID
     */
    @ApiModelProperty(value = "总能量值")
    private Long totalEnergy;

    @ApiModelProperty(value = "当前能量值")
    private Long currentEnergy;

    public Long getTotalEnergy() {
        return totalEnergy;
    }

    public void setTotalEnergy(Long totalEnergy) {
        this.totalEnergy = totalEnergy;
    }

    public Long getCurrentEnergy() {
        return currentEnergy;
    }

    public void setCurrentEnergy(Long currentEnergy) {
        this.currentEnergy = currentEnergy;
    }
}
