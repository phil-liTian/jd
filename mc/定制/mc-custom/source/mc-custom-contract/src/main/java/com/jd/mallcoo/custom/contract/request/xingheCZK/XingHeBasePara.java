package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class XingHeBasePara {
    @JsonProperty("LoginId")
    private String loginId;

    @JsonProperty("LoginIdType")
    private String loginIdType;

    @JsonProperty("ReChannel")
    private String reChannel;

    public String getLoginId() {
        return loginId;
    }

    public void setLoginId(String loginId) {
        this.loginId = loginId;
    }

    public String getLoginIdType() {
        return loginIdType;
    }

    public void setLoginIdType(String loginIdType) {
        this.loginIdType = loginIdType;
    }

    public String getReChannel() {
        return reChannel;
    }

    public void setReChannel(String reChannel) {
        this.reChannel = reChannel;
    }
}
