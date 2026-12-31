package com.jd.mallcoo.service.contract.dto.v2.openapi.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券码Model
 */
@ApiModel("券码Model")
public class BatchUseCoupon_In {

    @ApiModelProperty(value = "券码【必填】", required = true)
    private String VCode;

    public BatchUseCoupon_In() {
    }

    public BatchUseCoupon_In(String VCode) {
        this.VCode = VCode;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }
}