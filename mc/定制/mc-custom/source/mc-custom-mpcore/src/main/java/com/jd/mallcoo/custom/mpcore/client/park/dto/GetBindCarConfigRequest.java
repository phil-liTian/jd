package com.jd.mallcoo.custom.mpcore.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-15
 */
public class GetBindCarConfigRequest {
    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    private long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
