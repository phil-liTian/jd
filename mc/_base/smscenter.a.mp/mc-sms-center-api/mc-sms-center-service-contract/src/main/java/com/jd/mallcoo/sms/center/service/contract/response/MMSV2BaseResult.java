package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class MMSV2BaseResult {
    /**
     * 第三方返回值
     */
    @ApiModelProperty(value = "第三方返回值", name = "Code")
    @JsonProperty("Code")
    private String code ;
    /**
     * 第三方返回信息
     */
    @ApiModelProperty(value = "第三方", name = "Message")
    @JsonProperty("Message")
    private String message ;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
