package com.jd.mallcoo.custom.mpcore.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class getMedalListByMallIDRequest {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    private long mallId;
    /**
     * 	0/禁用，1启用，不传或者-1取全部状态
     */
    @JsonProperty("status")
    private  Integer status;
    /**
     * 勋章类型0-标准勋章/1-升降级勋章
     */
    @JsonProperty("type")
    private  Integer type;
    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
