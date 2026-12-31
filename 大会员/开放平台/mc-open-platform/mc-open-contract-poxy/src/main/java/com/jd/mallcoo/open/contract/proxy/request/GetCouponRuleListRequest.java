package com.jd.mallcoo.open.contract.proxy.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.GetCouponRuleListIn;

import java.util.ArrayList;
import java.util.List;

public class GetCouponRuleListRequest {

    @JsonProperty("GetCouponRuleInList")
    private List<GetCouponRuleListIn> getCouponRuleInList = new ArrayList<>();

    public List<GetCouponRuleListIn> getGetCouponRuleInList() {
        return getCouponRuleInList;
    }

    public void setGetCouponRuleInList(List<GetCouponRuleListIn> getCouponRuleInList) {
        this.getCouponRuleInList = getCouponRuleInList;
    }
}
