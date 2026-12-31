package com.jd.paas.custom.service.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
public class MallInfoSimpleModel {
    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private long groupId;
    /**
     * 商场ID
      */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
