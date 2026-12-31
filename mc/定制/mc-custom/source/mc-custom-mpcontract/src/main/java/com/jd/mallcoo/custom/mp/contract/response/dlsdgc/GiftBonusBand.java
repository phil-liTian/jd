package com.jd.mallcoo.custom.mp.contract.response.dlsdgc;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;
import java.util.UUID;

public class GiftBonusBand implements Serializable {

    /*区间标识*/
    @ApiModelProperty(value = "区间标识")
    private String identifier;

    /*最小积分*/
    @ApiModelProperty(value = "最小积分")
    private Integer minBonus;

    /*最大积分*/
    @ApiModelProperty(value = "最大积分")
    private Integer maxBonus;

    public String getIdentifier() {
        return identifier;
    }

    public void setIdentifier(String identifier) {
        this.identifier = identifier;
    }

    public Integer getMinBonus() {
        return minBonus;
    }

    public void setMinBonus(Integer minBonus) {
        this.minBonus = minBonus;
    }

    public Integer getMaxBonus() {
        return maxBonus;
    }

    public void setMaxBonus(Integer maxBonus) {
        this.maxBonus = maxBonus;
    }

}
