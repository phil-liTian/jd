package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class MMSV2Response<T> {
    /**
     * code
     */
    @ApiModelProperty(value = "Code", name = "Code")
    @JsonProperty("Code")
    private int code;
    /**
     * 错误信息
     */
    @ApiModelProperty(value = "错误信息", name = "Message")
    @JsonProperty("Message")
    private String message;

    /**
     * 数据
     */
    @ApiModelProperty(value = "数据", name = "Data")
    @JsonProperty("Data")
    private T data;

    public MMSV2Response(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public MMSV2Response(int code,T data, String message) {
        this.code = code;
        this.data = data;
        this.message=message;
    }
    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }
}
