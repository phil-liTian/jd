package com.jd.mallcoo.service.contract.dto.v1.openapi.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 第三方券码
 */
@ApiModel("第三方券码")
public class VCode {

    @ApiModelProperty(value = "券码", required = false)
    private String Code;

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
    }
}