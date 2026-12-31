package com.jd.mallcoo.sms.center.service.core.client.tsp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-07-26
 */
public class BaseResponse<T> {

    @JsonProperty(value = "m")
    private int code;

    @JsonProperty(value = "d")
    private T data;

    @JsonProperty(value = "e")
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