package com.jd.mallcoo.cardvoucher.client.tuan.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 优惠券过期通知响应
 */
@Data
@Accessors(chain = true)
public class CouponExpiredNotifyResponse {
    private Boolean success;
    private String message;
}