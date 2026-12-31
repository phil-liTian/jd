package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 校验验证码请求
 */
@Data
@Accessors(chain = true)
public class CheckVCodeRequest {
    private Long mallId;
    private String vCode;
}