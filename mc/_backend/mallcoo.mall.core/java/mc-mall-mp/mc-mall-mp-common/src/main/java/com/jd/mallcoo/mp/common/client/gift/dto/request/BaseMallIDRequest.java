package com.jd.mallcoo.mp.common.client.gift.dto.request;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;

@JsonInclude(JsonInclude.Include.NON_NULL)
public class BaseMallIDRequest {


    @JsonProperty("MallID")
    private long mallID;

    // Getter and setter

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
