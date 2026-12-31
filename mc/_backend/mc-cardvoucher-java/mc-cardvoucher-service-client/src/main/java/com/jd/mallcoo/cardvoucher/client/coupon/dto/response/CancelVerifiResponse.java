package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 取消核销响应
 */
@Data
@Accessors(chain = true)
public class CancelVerifiResponse {
    private Boolean success;
    private String message;
}