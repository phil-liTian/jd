package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 取消核销请求
 */
@Data
@Accessors(chain = true)
public class CancelVerifiRequest {
    private Long mallId;
    private String vCode;
    private String cancelReason;
}