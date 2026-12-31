package com.jd.mallcoo.custom.contract.response.hangtiankej;

import io.swagger.annotations.ApiModelProperty;

/**
 * 写字楼认证响应
 * @author JoyCode
 * @date 2025-03-06
 */
public class HangtiankejOfficeCertResponse {

    @ApiModelProperty("认证结果：true-成功，false-失败")
    private Boolean success;

    @ApiModelProperty("失败原因")
    private String message;

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}