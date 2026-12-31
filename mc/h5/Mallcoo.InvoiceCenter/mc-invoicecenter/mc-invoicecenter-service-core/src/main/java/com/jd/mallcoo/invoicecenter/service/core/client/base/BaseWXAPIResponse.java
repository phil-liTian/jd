package com.jd.mallcoo.invoicecenter.service.core.client.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 11:33
 * @desc : 文件描述
 */
public class BaseWXAPIResponse<T> {
    @JsonProperty("wxm")
    private Long wxm;
    @JsonProperty("wxe")
    private Object wxe;
    @JsonProperty("d")
    private T data;
    @JsonProperty("m")
    private Integer code;
    @JsonProperty("e")
    private String message;

    public Long getWxm() {
        return wxm;
    }

    public void setWxm(Long wxm) {
        this.wxm = wxm;
    }

    public Object getWxe() {
        return wxe;
    }

    public void setWxe(Object wxe) {
        this.wxe = wxe;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
