package com.jd.mallcoo.sms.center.mp.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-16
 */
public class BaseResponse<T> {
    /**
     * code
     */
    @ApiModelProperty(value = "Code", name = "m")
    @JsonProperty("m")
    private int code;
    /**
     * 错误信息
     */
    @ApiModelProperty(value = "错误信息", name = "e")
    @JsonProperty("e")
    private String message;
    /**
     * 返回内容
     */
    @ApiModelProperty(value = "返回内容", name = "d")
    @JsonProperty("d")
    private  T data;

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
