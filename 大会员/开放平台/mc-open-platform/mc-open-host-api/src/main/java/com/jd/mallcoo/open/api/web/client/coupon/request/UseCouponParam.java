package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 核销券请求
 */
@Data
public class UseCouponParam {
    private Long mallID;
    private Long couponID;
    private String vCode;
    private Long shopID;
    private String shopCode;
    private String operatorID;
    private String password;
}