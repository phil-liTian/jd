package com.jd.mallcoo.common.apidto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author gelian
 * @date 2025/2/17
 */
public class ResponseModel<T> {
    @JsonProperty("m")
    private int code;
    @JsonProperty("e")
    private String message;
    @JsonProperty("d")
    private T data;

    public ResponseModel() {
    }

    public ResponseModel(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public int getCode() {
        return this.code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return this.message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public T getData() {
        return this.data;
    }

    public void setData(T data) {
        this.data = data;
    }
}
