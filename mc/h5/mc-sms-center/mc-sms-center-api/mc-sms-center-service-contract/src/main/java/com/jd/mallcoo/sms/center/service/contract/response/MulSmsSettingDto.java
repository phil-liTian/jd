package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author lxq
 * @date 2023-05-26
 */
public class MulSmsSettingDto {
    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 单次群发限制
     */
    @JsonProperty("Limit")
    private int limit;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getLimit() {
        return limit;
    }

    public void setLimit(int limit) {
        this.limit = limit;
    }
}
