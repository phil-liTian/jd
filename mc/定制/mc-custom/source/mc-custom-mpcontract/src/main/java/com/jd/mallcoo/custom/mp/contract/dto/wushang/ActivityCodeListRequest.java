package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class ActivityCodeListRequest extends BasePageRequestV2 {
    private String crmactcode;

    public String getCrmactcode() {
        return crmactcode;
    }

    public void setCrmactcode(String crmactcode) {
        this.crmactcode = crmactcode;
    }
}
