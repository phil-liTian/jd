package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 密码使用请求
 */
@Data
@Accessors(chain = true)
public class PasswordUseRequest {
    private Long mallId;
    private String vCode;
    private String password;
}