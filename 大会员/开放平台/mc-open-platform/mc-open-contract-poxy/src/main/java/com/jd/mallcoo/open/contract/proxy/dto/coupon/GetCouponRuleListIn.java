package com.jd.mallcoo.open.contract.proxy.dto.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GetCouponRuleListIn {
    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private Long cvrId;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    private Long putInId;

    public GetCouponRuleListIn() {
    }

    public GetCouponRuleListIn(Long cvrId, Long putInId) {
        this.cvrId = cvrId;
        this.putInId = putInId;
    }

    public Long getCvrId() {
        return cvrId;
    }

    public void setCvrId(Long cvrId) {
        this.cvrId = cvrId;
    }

    public Long getPutInId() {
        return putInId;
    }

    public void setPutInId(Long putInId) {
        this.putInId = putInId;
    }
}
