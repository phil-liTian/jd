package com.jd.mallcoo.cardvoucher.client.tuan.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.time.LocalDateTime;

/**
 * 优惠券过期通知请求
 */
@Data
@Accessors(chain = true)
public class CouponExpiredNotifyRequest {
    //
    // 摘要:
    //     券业务号(订单项ID)
    private String BussinessId;

    //
    // 摘要:
    //     券ID
    private long CouponId;

    //
    // 摘要:
    //     券过期时间
    private LocalDateTime ExpiredTime;
}