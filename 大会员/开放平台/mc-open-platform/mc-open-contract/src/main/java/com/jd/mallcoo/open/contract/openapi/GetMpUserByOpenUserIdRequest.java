package com.jd.mallcoo.open.contract.openapi;

import com.fasterxml.jackson.annotation.JsonProperty;

import javax.validation.constraints.NotBlank;

public class GetMpUserByOpenUserIdRequest {

    @NotBlank
    @JsonProperty("OpenUserID")
    private String openUserId;

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }
}
