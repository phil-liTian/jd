package com.jd.mallcoo.mall.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ManualRefundOrderResponse {

    @JsonProperty("ManualRefundOrderCount")
    private Long manualRefundOrderCount;

    public Long getManualRefundOrderCount() {
        return manualRefundOrderCount;
    }

    public void setManualRefundOrderCount(Long manualRefundOrderCount) {
        this.manualRefundOrderCount = manualRefundOrderCount;
    }
}
