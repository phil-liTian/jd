package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 校验验证码响应
 */
@Data
@Accessors(chain = true)
public class CheckVCodeResponse {
    private Boolean valid;
    private String vCode;
    private String couponName;
    private String status;
}