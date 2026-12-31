package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 作废券请求
 */
@Data
public class InvalidCouponParam {
    private Long mallID;
    private Long couponID;
    private String vCode;
    private String reason;
}