package com.jd.mallcoo.open.contract.proxy.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.GetCouponRuleListOut;

import java.util.List;

public class GetCouponRuleListResponse {

    @JsonProperty("GetCouponRuleOutList")
    private List<GetCouponRuleListOut> getCouponRuleOutList;

    public List<GetCouponRuleListOut> getGetCouponRuleOutList() {
        return getCouponRuleOutList;
    }

    public void setGetCouponRuleOutList(List<GetCouponRuleListOut> getCouponRuleOutList) {
        this.getCouponRuleOutList = getCouponRuleOutList;
    }
}
