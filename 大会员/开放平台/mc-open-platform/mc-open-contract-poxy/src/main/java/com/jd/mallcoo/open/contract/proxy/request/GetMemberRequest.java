package com.jd.mallcoo.open.contract.proxy.request;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GetMemberRequest {

    @JsonProperty("MallID")
    private Long mallId;

    @JsonProperty("Token")
    private String token;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }
}
