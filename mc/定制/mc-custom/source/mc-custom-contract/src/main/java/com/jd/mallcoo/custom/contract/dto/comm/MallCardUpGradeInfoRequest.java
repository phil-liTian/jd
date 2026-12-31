package com.jd.mallcoo.custom.contract.dto.comm;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class MallCardUpGradeInfoRequest extends BaseMallIDRequest {
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
