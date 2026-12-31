package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-使用优惠券请求
 */
@Data
@Accessors(chain = true)
public class UseCouponOPRequest {
    private Long mallId;
    private String vCode;
    private Long shopId;
    private String verifyCode;
}