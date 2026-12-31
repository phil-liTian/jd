package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 根据用户和商户获取可用券列表请求
 */
@Data
public class GetCouponByUserAndShopParam {
    private Long mallID;
    private Long userID;
    private Long shopID;
    private Integer type;
    private Long minID;
    private Integer pageSize;
}