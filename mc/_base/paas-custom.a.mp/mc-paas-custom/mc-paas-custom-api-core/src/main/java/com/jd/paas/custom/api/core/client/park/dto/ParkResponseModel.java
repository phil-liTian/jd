package com.jd.paas.custom.api.core.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/2/28 14:25
 * @Desc TODO
 */

public class ParkResponseModel<T> {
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
