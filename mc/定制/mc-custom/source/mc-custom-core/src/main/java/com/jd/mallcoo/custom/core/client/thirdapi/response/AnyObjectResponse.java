package com.jd.mallcoo.custom.core.client.thirdapi.response;

import com.fasterxml.jackson.annotation.JsonProperty;

public class AnyObjectResponse<T>  {

    /**
     * code
     */
    @JsonProperty("Code")
    private  int code;
    /**
     * 返回值
     */
    @JsonProperty("Data")
    private T data;
    /**
     *
     */
    @JsonProperty("Message")
    private  String message;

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

