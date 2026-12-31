package com.jd.mallcoo.custom.core.client.wechar.dto;

public class PhoneRequest {
    public PhoneRequest(String code) {
        this.code = code;
    }

    private String code;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
