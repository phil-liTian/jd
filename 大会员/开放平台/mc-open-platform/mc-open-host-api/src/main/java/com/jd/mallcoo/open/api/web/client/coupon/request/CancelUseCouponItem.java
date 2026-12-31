package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

/**
 * 核销撤销项V2
 */
@Data
public class CancelUseCouponItem {
    private String vCode;
    private String traceID;
}