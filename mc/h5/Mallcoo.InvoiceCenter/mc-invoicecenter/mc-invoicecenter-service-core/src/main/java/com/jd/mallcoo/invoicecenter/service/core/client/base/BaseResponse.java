package com.jd.mallcoo.invoicecenter.service.core.client.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 11:20
 * @desc : 文件描述
 */
public class BaseResponse<T> {
    @JsonProperty("m")
    private int code;
    @JsonProperty("d")
    private T data;
    @JsonProperty("e")
    private String message;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
