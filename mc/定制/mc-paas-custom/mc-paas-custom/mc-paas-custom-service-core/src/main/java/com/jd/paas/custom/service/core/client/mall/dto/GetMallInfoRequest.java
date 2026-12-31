package com.jd.paas.custom.service.core.client.mall.dto;

public class GetMallInfoRequest {
    public GetMallInfoRequest(){}
    public GetMallInfoRequest(long mid)
    {
        this.mallid = mid;
    }

    private Long mallid;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }
}
