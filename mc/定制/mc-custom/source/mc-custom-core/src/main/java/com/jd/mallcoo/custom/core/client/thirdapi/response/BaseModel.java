package com.jd.mallcoo.custom.core.client.thirdapi.response;

import com.fasterxml.jackson.annotation.JsonProperty;

public class BaseModel {
    @JsonProperty("MpMallID")
    private Long mpMallID;

    public Long getMpMallID() {
        return mpMallID;
    }

    public void setMpMallID(Long mpMallID) {
        this.mpMallID = mpMallID;
    }
}
