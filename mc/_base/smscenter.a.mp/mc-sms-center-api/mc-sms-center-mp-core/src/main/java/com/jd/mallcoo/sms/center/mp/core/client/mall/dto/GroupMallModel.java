package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class GroupMallModel {

    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private long mallId ;

    /**
     * 项目名称
     */
    @JsonProperty("MallName")
    private String mallName ;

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
