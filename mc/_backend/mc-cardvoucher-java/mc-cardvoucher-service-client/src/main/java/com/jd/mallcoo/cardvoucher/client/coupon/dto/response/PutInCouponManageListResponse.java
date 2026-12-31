package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 投放优惠券列表响应
 */
@Data
@Accessors(chain = true)
public class PutInCouponManageListResponse {
    private List<PutInCouponManageItem> list;
    private Integer totalCount;
    
    @Data
    @Accessors(chain = true)
    public static class PutInCouponManageItem {
        private Long id;
        private Long ruleId;
        private String ruleName;
        private Integer putInCount;
        private Integer usedCount;
        private String putInType;
        private String status;
    }
}