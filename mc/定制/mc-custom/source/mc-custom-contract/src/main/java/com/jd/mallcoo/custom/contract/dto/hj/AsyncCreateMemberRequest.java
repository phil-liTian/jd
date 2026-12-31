package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class AsyncCreateMemberRequest extends BaseUserIdRequest {
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

}
