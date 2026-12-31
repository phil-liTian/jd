package com.jd.mallcoo.custom.contract.dto.xgll;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class XGLLUserDataRequest extends BaseUserIdRequest {
    private String code;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
