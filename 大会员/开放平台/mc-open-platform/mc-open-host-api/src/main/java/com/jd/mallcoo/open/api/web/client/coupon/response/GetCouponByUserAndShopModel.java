package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 根据用户和商户获取可用券列表响应
 */
@Data
public class GetCouponByUserAndShopModel {
    private Long count;
    private List<CouponInfo> couponInfoList;
}