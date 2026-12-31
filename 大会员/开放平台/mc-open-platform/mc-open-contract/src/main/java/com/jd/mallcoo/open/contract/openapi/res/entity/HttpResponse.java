package com.jd.mallcoo.open.contract.openapi.res.entity;

import java.util.Map;

public class HttpResponse {

    /**
     * 返回码 1：成功 其它：失败
     */
    private int code;

    /**
     * 返回状态描述
     */
    private String message;

    /**
     * 返回数据
     */
    private Map data;

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Map getData() {
        return data;
    }

    public void setData(Map data) {
        this.data = data;
    }

    public HttpResponse() {
    }

    public HttpResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public HttpResponse(int code, String message, Map data) {
        this.code = code;
        this.message = message;
        this.data = data;
    }

    @Override
    public String toString() {
        return "HttpResponse{" +
                "code=" + code +
                ", message='" + message + '\'' +
                ", data='" + data + '\'' +
                '}';
    }
}
