package com.jd.mallcoo.invitelease.api.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class GetMemberCardConfigRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    public GetMemberCardConfigRequest() {
    }

    public GetMemberCardConfigRequest(long mallId) {
        this.mallId = mallId;
    }
    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

}
