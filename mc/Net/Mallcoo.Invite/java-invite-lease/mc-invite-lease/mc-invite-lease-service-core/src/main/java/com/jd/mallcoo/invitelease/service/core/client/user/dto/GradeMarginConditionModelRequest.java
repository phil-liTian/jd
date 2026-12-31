package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class GradeMarginConditionModelRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 用户id
     */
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
