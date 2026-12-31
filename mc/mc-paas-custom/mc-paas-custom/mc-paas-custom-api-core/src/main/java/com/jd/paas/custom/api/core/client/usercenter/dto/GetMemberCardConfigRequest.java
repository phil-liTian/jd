package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取会员卡配置请求
 */
public class GetMemberCardConfigRequest {

    /**
     * 商场ID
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