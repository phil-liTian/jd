package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-08
 */
public class GiftDetailRequest {
    @JsonProperty("GiftID")
    private long giftId;

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId;

    public GiftDetailRequest() {
    }

    public GiftDetailRequest(long giftId, long mallId) {
        this.giftId = giftId;
        this.mallId = mallId;
    }

    public long getGiftId() {
        return giftId;
    }

    public void setGiftId(long giftId) {
        this.giftId = giftId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
