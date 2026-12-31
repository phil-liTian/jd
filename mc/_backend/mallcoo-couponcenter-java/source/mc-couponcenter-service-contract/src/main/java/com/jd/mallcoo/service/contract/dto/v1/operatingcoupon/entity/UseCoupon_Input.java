package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 核销详情[券核销接口]【输入】
 */
@ApiModel("核销详情[券核销接口]【输入】")
public class UseCoupon_Input {

    /**
     * 券码【必填】
     */
    @ApiModelProperty(value = "券码【必填】", required = true)
    private String VCode;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }
}
