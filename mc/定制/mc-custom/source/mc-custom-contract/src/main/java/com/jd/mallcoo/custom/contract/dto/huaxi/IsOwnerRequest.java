package com.jd.mallcoo.custom.contract.dto.huaxi;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class IsOwnerRequest extends BaseUserIdRequest {
    private String encryMobile;

    public String getEncryMobile() {
        return encryMobile;
    }

    public void setEncryMobile(String encryMobile) {
        this.encryMobile = encryMobile;
    }
}
