package com.jd.mallcoo.custom.mp.contract.dto.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class UpdateUserIdRequest extends BaseMallIDRequest {
    private Long oUserId;
    private Long nUserId;

    public Long getoUserId() {
        return oUserId;
    }

    public void setoUserId(Long oUserId) {
        this.oUserId = oUserId;
    }

    public Long getnUserId() {
        return nUserId;
    }

    public void setnUserId(Long nUserId) {
        this.nUserId = nUserId;
    }
}
