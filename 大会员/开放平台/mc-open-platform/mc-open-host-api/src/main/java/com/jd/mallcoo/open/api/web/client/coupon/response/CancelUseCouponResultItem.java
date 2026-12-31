package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;

/**
 * 核销撤销结果项V2
 */
@Data
public class CancelUseCouponResultItem {
    private String vCode;
    private String traceID;
    private Boolean isSuccess;
    private Integer code;
    private String msg;
}