package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 取消核销检查响应
 */
@Data
@Accessors(chain = true)
public class CancelVerifiCheckResponse {
    private Boolean canCancel;
    private String message;
}