package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-根据用户和店铺获取优惠券请求
 */
@Data
@Accessors(chain = true)
public class GetCouponByUserAndShopOPRequest {
    private Long mallId;
    private Long userId;
    private Long shopId;
    private Integer pageIndex;
    private Integer pageSize;
}