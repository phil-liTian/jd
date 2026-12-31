package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class GetMemberCardConfigRequest {
    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private long mallId;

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
