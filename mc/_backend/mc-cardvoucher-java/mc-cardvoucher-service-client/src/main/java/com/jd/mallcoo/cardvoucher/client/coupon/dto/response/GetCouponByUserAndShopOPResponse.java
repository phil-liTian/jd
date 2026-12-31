package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * OpenAPI-根据用户和店铺获取优惠券响应
 */
@Data
@Accessors(chain = true)
public class GetCouponByUserAndShopOPResponse {
    private List<CouponUserShopItem> list;
    private Integer totalCount;
    
    @Data
    @Accessors(chain = true)
    public static class CouponUserShopItem {
        private String vCode;
        private String couponName;
        private String status;
    }
}