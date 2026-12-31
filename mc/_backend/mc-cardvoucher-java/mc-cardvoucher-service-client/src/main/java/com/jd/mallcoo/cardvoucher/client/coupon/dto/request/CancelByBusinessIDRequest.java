package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据业务ID取消请求
 */
@Data
@Accessors(chain = true)
public class CancelByBusinessIDRequest {
    private Long mallId;
    private String businessId;
    private String cancelReason;
}