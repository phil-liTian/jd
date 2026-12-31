package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

import java.util.List;

/**
 * 通过用户ID分页查询券列表响应
 */
@Data
public class CouponPageByUIDResult {
    private Long count;
    private List<CouponPageItem> couponPageByUIDList;
}