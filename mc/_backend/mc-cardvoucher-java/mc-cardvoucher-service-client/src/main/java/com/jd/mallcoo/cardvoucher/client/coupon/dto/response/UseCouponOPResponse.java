package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-使用优惠券响应
 */
@Data
@Accessors(chain = true)
public class UseCouponOPResponse {
    private Boolean success;
    private String vCode;
    private String message;
}