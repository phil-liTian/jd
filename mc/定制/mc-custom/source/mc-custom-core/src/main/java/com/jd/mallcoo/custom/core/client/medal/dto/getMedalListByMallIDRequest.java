package com.jd.mallcoo.custom.core.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class getMedalListByMallIDRequest {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    private long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
