package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class NEW_GetTicketDdetailRequest extends BaseUserIdRequest {
    private String ativityId;

    public String getAtivityId() {
        return ativityId;
    }

    public void setAtivityId(String ativityId) {
        this.ativityId = ativityId;
    }
}
