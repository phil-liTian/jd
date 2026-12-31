package com.jd.mallcoo.service.contract.dto.v1.rule.entity;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;


/**
 * 失败的第三方券码
 */
@ApiModel("失败的第三方券码")
public class FailVCode {

    @ApiModelProperty(value = "券码实体", required = false)
    private VCode VCode;

    @ApiModelProperty(value = "错误信息", required = false)
    private String Message;

    public VCode getVCode() {
        return VCode;
    }

    public void setVCode(VCode vCode) {
        VCode = vCode;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }
}
