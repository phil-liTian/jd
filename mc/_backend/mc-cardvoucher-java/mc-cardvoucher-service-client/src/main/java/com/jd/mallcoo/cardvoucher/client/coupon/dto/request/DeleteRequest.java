package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 删除请求
 */
@Data
@Accessors(chain = true)
public class DeleteRequest {
    private Long mallId;
    private Long id;
}