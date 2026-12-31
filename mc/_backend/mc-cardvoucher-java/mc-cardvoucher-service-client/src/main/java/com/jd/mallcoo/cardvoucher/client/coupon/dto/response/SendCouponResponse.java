package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 发放优惠券响应
 */
@Data
@Accessors(chain = true)
public class SendCouponResponse {
    private Boolean success;
    private String vCode;
    private String message;
}