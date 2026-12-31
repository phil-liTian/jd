package com.jd.paas.custom.api.core.client.medal.dto;

public class GrantMedalByMobileForOpenRequest {
    private Long mallID;
    private Long medalID;
    private String mobile;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getMedalID() {
        return medalID;
    }

    public void setMedalID(Long medalID) {
        this.medalID = medalID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
