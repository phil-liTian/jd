package com.jd.mallcoo.mp.common.client.coupon.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 根据CVRID和PutInID列表获取卡券规则列表请求
 * 对应 C#: GetCouponRuleListParam
 */
@Data
@Accessors(chain = true)
public class GetCouponRuleListByIDsRequest {

    /** 卡券规则查询条件列表 */
    @JsonProperty("GetCouponRuleInList")
    private List<GetCouponRuleInItem> couponRuleInList;

    @Data
    @Accessors(chain = true)
    public static class GetCouponRuleInItem {

        /** 卡券规则ID */
        @JsonProperty("CVRID")
        private Long cvrid;

        /** 投放ID */
        @JsonProperty("PutInID")
        private Long putInID;
    }
}
