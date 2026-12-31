package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-01-14
 */
public class GetRegionSubSetRequest {

    /***
     * 父级ID【0:查询所有父类，其他查询对应子类】
      */
    @JsonProperty("ParentID")
    private long parentId;

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }
}
