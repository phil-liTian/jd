package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class NEW_GiftCollectionRequest extends BaseUserIdRequest {
    private String ativityId;
    private String type;

    public String getAtivityId() {
        return ativityId;
    }

    public void setAtivityId(String ativityId) {
        this.ativityId = ativityId;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }
}
