package com.jd.mallcoo.open.contract.openapi.res.entity;

import com.fasterxml.jackson.annotation.JsonProperty;

public class MallCubeApiResponse {
    /**
     * 状态码
     */
    @JsonProperty("code")
    private int code;

    /**
     * 返回状态描述
     */
    @JsonProperty("msg")
    private String msg;
    /**
     * 返回数据
     */
    @JsonProperty("data")
    private Object data;

    @JsonProperty("result_code")
    private int resultCode;

    @JsonProperty("result_msg")
    private  String resultMsg;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public Object getData() {
        return data;
    }

    public void setData(Object data) {
        this.data = data;
    }

    public int getResultCode() {
        return resultCode;
    }

    public void setResultCode(int resultCode) {
        this.resultCode = resultCode;
    }

    public String getResultMsg() {
        return resultMsg;
    }

    public void setResultMsg(String resultMsg) {
        this.resultMsg = resultMsg;
    }
}
