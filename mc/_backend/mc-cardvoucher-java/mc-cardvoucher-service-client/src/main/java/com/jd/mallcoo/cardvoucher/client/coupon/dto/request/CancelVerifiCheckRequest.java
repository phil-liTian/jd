package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 取消核销检查请求
 */
@Data
@Accessors(chain = true)
public class CancelVerifiCheckRequest {
    private Long mallId;
    private String vCode;
}