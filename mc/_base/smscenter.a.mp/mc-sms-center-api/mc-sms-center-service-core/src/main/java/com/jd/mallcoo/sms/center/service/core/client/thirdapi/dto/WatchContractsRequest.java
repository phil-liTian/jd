package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
public class WatchContractsRequest {

    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * type
     */
    @JsonProperty("Type")
    private int type;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
