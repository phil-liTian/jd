package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class GetUserTypeRequest extends BaseUserIdRequest {

    /**
     * 用户身份
     * 0：普通用户
     * 1：非普通用户
     */
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

}
