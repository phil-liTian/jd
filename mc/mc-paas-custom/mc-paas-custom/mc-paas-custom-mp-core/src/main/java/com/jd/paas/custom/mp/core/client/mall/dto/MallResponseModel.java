package com.jd.paas.custom.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/2/17 15:56
 * @Desc TODO
 */
public class MallResponseModel<T> {
    @JsonProperty("m")
    private Integer code;
    @JsonProperty("d")
    private T data;
    @JsonProperty("e")
    private String message;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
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
