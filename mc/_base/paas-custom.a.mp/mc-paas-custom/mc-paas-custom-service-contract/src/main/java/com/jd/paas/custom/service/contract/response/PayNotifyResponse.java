package com.jd.paas.custom.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.HashMap;
import java.util.List;

public class PayNotifyResponse {
    public PayNotifyResponse(int code) {
        this.code = code;
    }

    public PayNotifyResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    @JsonProperty("Code")
    private int code;
    @JsonProperty("Message")
    private String message;
    @JsonProperty("Extension")
    private List<HashMap<String, String>> extension;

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

    public List<HashMap<String, String>> getExtension() {
        return extension;
    }

    public void setExtension(List<HashMap<String, String>> extension) {
        this.extension = extension;
    }

}
