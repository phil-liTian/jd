package com.jdd.mallcoo.risk.control.common.vo;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 用于crm2.0的接口返回值包装
 *
 * @author yuanchengman
 * @date 2020-12-17
 */
public class CrmV2Result<T> {
    @JsonProperty("m")
    private Integer code;

    @JsonProperty("d")
    private T data;

    @JsonProperty("e")
    private String msg;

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

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}
