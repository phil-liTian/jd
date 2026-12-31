package com.jd.paas.custom.service.core.client.coupon.dto;

import java.util.List;

public class ByBusinessIDRequest {
    private Long mallid;
    private List<String> businessIDList;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public List<String> getBusinessIDList() {
        return businessIDList;
    }

    public void setBusinessIDList(List<String> businessIDList) {
        this.businessIDList = businessIDList;
    }
}
