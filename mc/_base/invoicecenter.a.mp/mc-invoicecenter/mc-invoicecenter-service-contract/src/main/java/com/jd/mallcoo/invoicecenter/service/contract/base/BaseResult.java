package com.jd.mallcoo.invoicecenter.service.contract.base;

import com.fasterxml.jackson.annotation.JsonAutoDetect;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:13
 * @desc : 文件描述
 */
@JsonAutoDetect(getterVisibility = JsonAutoDetect.Visibility.NONE)
public class BaseResult<T> {
    @JsonProperty("m")
    private int Code;
    @JsonProperty("e")
    private String Message;
    @JsonProperty("d")
    private T Data;

    public BaseResult() {
        this.Code = 1;
        this.Message = "";
    }

    public BaseResult(T data) {
        this.Code = 1;
        this.Message = "";
        this.Data = data;
    }

    public BaseResult(int bizCode, String msg) {
        this.Code = bizCode;
        this.Message = msg;
    }

    public BaseResult(int bizCode, String msg, T data) {
        this.Code = bizCode;
        this.Message = msg;
        this.Data = data;
    }


    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    public T getData() {
        return Data;
    }

    public void setData(T data) {
        Data = data;
    }
}
