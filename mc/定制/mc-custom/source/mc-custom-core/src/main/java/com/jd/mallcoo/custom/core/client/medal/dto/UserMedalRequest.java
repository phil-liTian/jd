package com.jd.mallcoo.custom.core.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-08
 */
public class UserMedalRequest {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    private long mallId;
    /**
     * 用户Id
     */
    @JsonProperty("userID")
    private long userId;

    public UserMedalRequest(long mallId, long userId) {
        this.mallId = mallId;
        this.userId = userId;
    }

    public UserMedalRequest() {
    }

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
