package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class THPreferentialListRequest extends BasePageRequestV2 {
    private  String name;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
