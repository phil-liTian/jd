package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * OpenAPI-获取投放规则管理响应
 */
@Data
@Accessors(chain = true)
public class GetPutInCouponRuleManageOPResponse {
    private List<PutInCouponRuleItem> list;
    private Integer totalCount;
    
    @Data
    @Accessors(chain = true)
    public static class PutInCouponRuleItem {
        private Long id;
        private String ruleName;
        private Integer putInCount;
    }
}