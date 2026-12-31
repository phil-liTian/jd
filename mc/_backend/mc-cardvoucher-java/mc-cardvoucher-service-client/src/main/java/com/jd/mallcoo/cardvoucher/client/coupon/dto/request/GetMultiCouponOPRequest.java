package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * OpenAPI-获取多张优惠券请求
 */
@Data
@Accessors(chain = true)
public class GetMultiCouponOPRequest {
    private Long mallId;
    private List<String> vCodes;
}