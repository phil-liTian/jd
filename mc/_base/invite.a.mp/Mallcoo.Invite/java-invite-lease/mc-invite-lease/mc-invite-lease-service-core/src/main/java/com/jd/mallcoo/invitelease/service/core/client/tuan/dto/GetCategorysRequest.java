package com.jd.mallcoo.invitelease.service.core.client.tuan.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-25
 */
public class GetCategorysRequest{
    /**
     * 商场ID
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
