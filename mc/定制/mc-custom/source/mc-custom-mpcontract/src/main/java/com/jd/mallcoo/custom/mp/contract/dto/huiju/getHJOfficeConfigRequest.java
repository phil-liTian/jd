package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class getHJOfficeConfigRequest extends BasePageRequestV2 {
    private String officeName;

    public String getOfficeName() {
        return officeName;
    }

    public void setOfficeName(String officeName) {
        this.officeName = officeName;
    }
}
