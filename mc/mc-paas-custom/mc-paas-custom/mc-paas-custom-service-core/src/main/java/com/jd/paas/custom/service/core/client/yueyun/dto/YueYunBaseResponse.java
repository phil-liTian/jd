package com.jd.paas.custom.service.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class YueYunBaseResponse<T> {
    @JsonProperty("result_code")
    private int result_code;
    @JsonProperty("data")
    private T data;
    @JsonProperty("result_msg")
    private String result_msg;

    public int getResult_code() {
        return result_code;
    }

    public void setResult_code(int result_code) {
        this.result_code = result_code;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public String getResult_msg() {
        return result_msg;
    }

    public void setResult_msg(String result_msg) {
        this.result_msg = result_msg;
    }
}
