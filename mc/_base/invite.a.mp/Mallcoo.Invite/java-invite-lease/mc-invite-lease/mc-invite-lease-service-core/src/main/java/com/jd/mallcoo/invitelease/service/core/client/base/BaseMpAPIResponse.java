package com.jd.mallcoo.invitelease.service.core.client.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * mallcoo C#标准接口返回值
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public class BaseMpAPIResponse<T>{
    @JsonProperty("Code")
    private int code;
    @JsonProperty("Data")
    private T data;
    @JsonProperty("Message")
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
