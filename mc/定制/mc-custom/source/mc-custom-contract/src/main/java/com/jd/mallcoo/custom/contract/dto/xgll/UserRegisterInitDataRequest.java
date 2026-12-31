package com.jd.mallcoo.custom.contract.dto.xgll;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class UserRegisterInitDataRequest extends BaseUserIdRequest {
    private Boolean registerSLC;

    public Boolean getRegisterSLC() {
        return registerSLC;
    }

    public void setRegisterSLC(Boolean registerSLC) {
        this.registerSLC = registerSLC;
    }
}
