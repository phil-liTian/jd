package com.jd.mallcoo.open.contract.proxy.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author zhangzhiheng19
 */
public class GetUserRequest {

    @JsonProperty("UID")
    private Long userId;

    @JsonProperty("MallID")
    private Long mallId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
