package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

/**
 * 优惠券信息
 */
@Data
public class Coupon {
    /** 券码 */
    private String vCode;
    /** 券抵扣金额（分） */
    private Integer discount;
}