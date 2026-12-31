package com.jd.mallcoo.service.contract.dto.v1.openapi.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 失败的第三方券码
 * @author gelian
 * @date 2025/2/11
 */
@ApiModel("失败的第三方券码")
public class FailVCode {

    @ApiModelProperty(value = "券码", required = false)
    private VCode VCode;

    @ApiModelProperty(value = "错误信息", required = false)
    private String Message;

    public VCode getVCode() {
        return VCode;
    }

    public void setVCode(VCode VCode) {
        this.VCode = VCode;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }
}
