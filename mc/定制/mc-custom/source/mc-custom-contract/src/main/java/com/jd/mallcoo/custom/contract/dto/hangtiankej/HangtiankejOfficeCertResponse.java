package com.jd.mallcoo.custom.contract.dto.hangtiankej;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 写字楼认证响应
 * @author JoyCode
 * @date 2025-03-06
 */
@ApiModel(description = "写字楼认证响应")
public class HangtiankejOfficeCertResponse {

    @ApiModelProperty(value = "是否成功")
    private Boolean success;

    @ApiModelProperty(value = "消息")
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