package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-取消使用响应
 */
@Data
@Accessors(chain = true)
public class CancelUseOPResponse {
    private Boolean success;
    private String message;
}