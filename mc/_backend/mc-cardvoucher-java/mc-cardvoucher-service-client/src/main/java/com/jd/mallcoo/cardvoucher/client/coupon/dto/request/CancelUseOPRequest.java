package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-取消使用请求
 */
@Data
@Accessors(chain = true)
public class CancelUseOPRequest {
    private Long mallId;
    private String vCode;
    private String cancelReason;
}