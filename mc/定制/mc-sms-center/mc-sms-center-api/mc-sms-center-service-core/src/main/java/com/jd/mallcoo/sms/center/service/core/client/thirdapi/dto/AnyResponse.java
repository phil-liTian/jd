package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-02-22
 */
public class AnyResponse {
    /**
     * code
     */
    @JsonProperty("Code")
    private  int code;
    /**
     * 返回值
     */
    @JsonProperty("Data")
    private String data;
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

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
