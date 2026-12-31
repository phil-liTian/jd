package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

public class GetMallInfoRequest {
    private Long mallid;

    private Long MallID;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
        this.MallID = mallid;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }
}
