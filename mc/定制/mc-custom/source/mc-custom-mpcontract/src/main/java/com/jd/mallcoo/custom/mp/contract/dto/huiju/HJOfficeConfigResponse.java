package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class HJOfficeConfigResponse extends BaseDto {
    private String officeName;

    public String getOfficeName() {
        return officeName;
    }

    public void setOfficeName(String officeName) {
        this.officeName = officeName;
    }
}
