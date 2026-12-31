package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class CheckUserMemberRequest {
    @JsonProperty("MallID")
    private long mallId;

    @JsonProperty("UserID")
    private long userId;

    @JsonProperty("TuanID")
    private long tuanId;
}
