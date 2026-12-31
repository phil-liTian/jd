package com.jd.mallcoo.open.contract.openapi;

import javax.validation.constraints.NotBlank;

public class GetUserByOpenUserIdRequest {

    @NotBlank
    private String openUserId;

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }
}
