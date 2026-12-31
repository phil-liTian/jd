package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

@Data
public class GetCouponRuleListParam {
    @JsonProperty("GetCouponRuleInList")
    private List<GetCouponRuleListIn> getCouponRuleInList;
}
