package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class RefIDResponse {
    @JsonProperty("VipCode")
    private String VipCode;

    public String getVipCode() {
        return VipCode;
    }

    public void setVipCode(String vipCode) {
        VipCode = vipCode;
    }
}
