package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-28
 */
public class AllMallListModel {
    /**
     * MallID
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     *  名称
     */
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 项目状态
     */
    @JsonProperty("Status")
    private Integer status;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
