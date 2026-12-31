package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 * 获取积分清零计划
 */
public class UserExpiredBonusRequest {
    //
    // 摘要:
    //     商场ID
    @JsonProperty("MallID")
    private long mallId;

    //
    // 摘要:
    //     用户ID
    @JsonProperty("UserID")
    private long userId;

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
