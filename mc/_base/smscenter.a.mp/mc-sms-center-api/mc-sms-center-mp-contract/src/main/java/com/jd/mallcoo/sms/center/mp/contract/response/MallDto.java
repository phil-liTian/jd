package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-02-04
 */
public class MallDto {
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
