package com.jd.mallcoo.open.contract.proxy.dto.rpc;

import com.fasterxml.jackson.annotation.JsonProperty;

public class APIResponse<T> {

    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("Data")
    private T data;
    @JsonProperty("Message")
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
