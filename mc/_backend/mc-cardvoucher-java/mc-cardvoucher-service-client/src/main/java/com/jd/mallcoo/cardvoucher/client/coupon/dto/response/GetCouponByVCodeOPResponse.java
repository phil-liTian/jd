package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-根据验证码获取优惠券响应
 */
@Data
@Accessors(chain = true)
public class GetCouponByVCodeOPResponse {
    private String vCode;
    private String couponName;
    private String status;
    private String expireTime;
}