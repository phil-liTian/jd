package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 添加保级记录
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public class AddProtectionRecordRequest {
    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 用户Id
     */
    @JsonProperty("UserID")
    private long userId;

    public AddProtectionRecordRequest(long mallId, long userId) {
        this.mallId = mallId;
        this.userId = userId;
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
