package com.jd.paas.custom.service.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
public class GetGroupMallRequest {
    /**
     *  根据商场ID，查询所有同集团商场
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private long groupId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }
}
