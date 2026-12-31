package com.jd.mallcoo.custom.contract.dto.huaxi;

public class IsOwnerResponse {
    private Boolean isOwner;
    private String mobile;

    public Boolean getOwner() {
        return isOwner;
    }

    public void setOwner(Boolean owner) {
        isOwner = owner;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
