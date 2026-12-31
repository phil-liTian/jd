package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 通过券码或ID查询券详情请求
 */
@Data
public class CouponByIDOrVCodeParam {
    private Long mallID;
    private Long couponID;
    private String vCode;
}