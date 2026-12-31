package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-06
 */
public class UserExpiredBounsRequest {
    //
    // 摘要:
    //     商场ID
    @JsonProperty("MallID")
    private long mallId;

    //
    // 摘要:
    //     用户ID
    @JsonProperty("UserID")
    private long userId ;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
