package com.jd.mallcoo.invoicecenter.service.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ResponseModel<T> {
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
