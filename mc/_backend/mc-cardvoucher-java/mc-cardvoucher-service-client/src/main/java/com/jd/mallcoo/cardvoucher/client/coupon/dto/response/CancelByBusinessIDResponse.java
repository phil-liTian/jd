package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据业务ID取消响应
 */
@Data
@Accessors(chain = true)
public class CancelByBusinessIDResponse {
    private Boolean success;
    private String message;
}