package com.jdd.mallcoo.risk.control.common.vo;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
public class ResultVO2<T> {
    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("Msg")
    private String msg;
    @JsonProperty("Data")
    private T data;

    public ResultVO2() {
    }

    public ResultVO2(T data) {
        this.code = 1;
        this.msg = "ok";
        this.data = data;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }
}
