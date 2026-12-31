package com.jd.mallcoo.custom.mpcore.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * mallcoo C#标准接口返回值
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public class BaseMcAPIResponse<T>{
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
