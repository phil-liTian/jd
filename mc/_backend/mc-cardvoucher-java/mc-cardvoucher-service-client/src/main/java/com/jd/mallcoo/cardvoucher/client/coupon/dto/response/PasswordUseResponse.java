package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 密码使用响应
 */
@Data
@Accessors(chain = true)
public class PasswordUseResponse {
    private Boolean success;
    private String message;
}