package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 通过用户ID分页查询券列表请求
 */
@Data
public class CouponPageByUIDParam {
    private Long mallID;
    private Long userID;
    private Integer cardVoucherType;
    private Integer useCouponState;
    private Long minID;
    private Integer pageSize;
}