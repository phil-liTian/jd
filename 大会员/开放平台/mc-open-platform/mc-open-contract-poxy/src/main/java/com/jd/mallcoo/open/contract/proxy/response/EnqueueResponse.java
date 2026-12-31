package com.jd.mallcoo.open.contract.proxy.response;

import com.fasterxml.jackson.annotation.JsonProperty;

public class EnqueueResponse {

    /**
     * 状态码，比如1代表响应成功
     */
    @JsonProperty("m")
    public int code;

    /**
     * 响应信息，用来说明响应情况
     */
    @JsonProperty("e")
    public String msg;

    /**
     * 响应信息
     */
    @JsonProperty("d")
    public String data;

    public int getCode() {
        return this.code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMsg() {
        return this.msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public String getData() {
        return this.data;
    }

    public void setData(String data) {
        this.data = data;
    }
}
