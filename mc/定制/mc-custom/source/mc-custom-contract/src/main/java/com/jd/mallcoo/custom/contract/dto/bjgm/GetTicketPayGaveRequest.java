package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class GetTicketPayGaveRequest extends BaseUserIdRequest {
    private String serialId;

    public String getSerialId() {
        return serialId;
    }

    public void setSerialId(String serialId) {
        this.serialId = serialId;
    }
}
