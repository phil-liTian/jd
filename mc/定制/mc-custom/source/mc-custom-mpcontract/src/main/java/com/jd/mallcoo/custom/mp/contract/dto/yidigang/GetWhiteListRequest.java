package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class GetWhiteListRequest extends BasePageRequestV2 {
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
