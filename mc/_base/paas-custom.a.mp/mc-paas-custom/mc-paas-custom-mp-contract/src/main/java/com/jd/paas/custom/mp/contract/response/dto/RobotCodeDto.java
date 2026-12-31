package com.jd.paas.custom.mp.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-01-22
 */
public class RobotCodeDto {

    @JsonProperty("Code")
    @ApiModelProperty(value = "code",name = "Code")
    private String code;

    public RobotCodeDto() {

    }
    public RobotCodeDto(String code) {
        this.code = code;
    }
    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
