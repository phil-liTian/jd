package com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:34
 * @desc : 文件描述
 */
public class WeComResponseModel<T> {
    @JsonProperty("bizCode")
    private Integer code;
    @JsonProperty("data")
    private T data;
    @JsonProperty("msg")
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
