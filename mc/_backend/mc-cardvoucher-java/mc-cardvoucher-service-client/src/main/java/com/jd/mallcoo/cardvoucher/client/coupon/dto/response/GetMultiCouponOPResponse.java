package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * OpenAPI-获取多张优惠券响应
 */
@Data
@Accessors(chain = true)
public class GetMultiCouponOPResponse {
    private List<CouponOPItem> list;
    
    @Data
    @Accessors(chain = true)
    public static class CouponOPItem {
        private String vCode;
        private String couponName;
        private String status;
    }
}