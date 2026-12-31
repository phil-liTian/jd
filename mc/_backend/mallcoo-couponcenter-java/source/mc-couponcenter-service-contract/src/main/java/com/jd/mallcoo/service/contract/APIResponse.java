package com.jd.mallcoo.service.contract;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 接口返回
 */
@ApiModel("接口返回")
public class APIResponse<T> {
    /**
     * 返回状态码
     */
    @ApiModelProperty(value = "返回状态码（APIClientCode枚举）", required = true)
    private int Code;

    /**
     * 返回数据
     */
    @ApiModelProperty(value = "返回数据", required = false)
    private T Data;

    /**
     * 返回状态描述
     */
    @ApiModelProperty(value = "返回状态描述", required = false)
    private String Message;

    /**
     * 构造函数
     */
    public APIResponse() {
        this.Code = APIClientCode.Success.getCode();
        this.Message = APIClientCode.Success.getDesc();
    }

    @com.fasterxml.jackson.annotation.JsonIgnore
    public APIResponse setResponse(APIClientCode code) {
        this.Code = code.getCode();
        this.Message = code.getDesc();
        return this;
    }

    @com.fasterxml.jackson.annotation.JsonIgnore
    public APIResponse setResponse(APIClientCode code, String msg) {
        this.Code = code.getCode();
        this.Message = msg;
        return this;
    }

    @com.fasterxml.jackson.annotation.JsonIgnore
    public APIResponse setResponse(APIResponse response) {
        this.Code = response.getCode();
        this.Message = response.getMessage();
        return this;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public T getData() {
        return Data;
    }

    public void setData(T data) {
        Data = data;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }
}
