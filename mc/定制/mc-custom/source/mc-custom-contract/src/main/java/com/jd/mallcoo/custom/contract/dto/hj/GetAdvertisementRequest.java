package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class GetAdvertisementRequest extends BaseMallIDRequest {
    private  Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
