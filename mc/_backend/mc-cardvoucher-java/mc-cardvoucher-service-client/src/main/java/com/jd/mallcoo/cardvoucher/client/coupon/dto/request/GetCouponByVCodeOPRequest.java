package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-根据验证码获取优惠券请求
 */
@Data
@Accessors(chain = true)
public class GetCouponByVCodeOPRequest {
    private Long mallId;
    private String vCode;
}