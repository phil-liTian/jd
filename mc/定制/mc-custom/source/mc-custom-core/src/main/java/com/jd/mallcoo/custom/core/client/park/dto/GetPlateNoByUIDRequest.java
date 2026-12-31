package com.jd.mallcoo.custom.core.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-09-19
 */
public class GetPlateNoByUIDRequest {
    /**
     * 用户id
     */
    @JsonProperty("UID")
    private long userId;
    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    private long mallId ;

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
