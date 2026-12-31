package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class BabyListRequest extends BasePageRequestV2 {
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
