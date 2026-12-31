package com.jd.paas.custom.service.core.client.mall.dto;

public class GetMallInfoRequest {
    public GetMallInfoRequest(){}
    public GetMallInfoRequest(long mid)
    {
        this.mallId = mid;
    }

    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }
}
