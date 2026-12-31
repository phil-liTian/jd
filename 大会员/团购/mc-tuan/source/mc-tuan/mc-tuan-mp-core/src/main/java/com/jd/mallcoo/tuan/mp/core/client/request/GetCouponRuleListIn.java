package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetCouponRuleListIn {

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private Long cVRID;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    private Long putInID;
}
