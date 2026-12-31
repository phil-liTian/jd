package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 使用优惠券响应
 */
@Data
@Accessors(chain = true)
public class UseCouponResponse {
    private Boolean success;
    private String vCode;
    private String message;
}