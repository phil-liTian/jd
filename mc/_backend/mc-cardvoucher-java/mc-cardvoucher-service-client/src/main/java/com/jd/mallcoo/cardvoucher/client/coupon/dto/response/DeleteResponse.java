package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 删除响应
 */
@Data
@Accessors(chain = true)
public class DeleteResponse {
    private Boolean success;
    private String message;
}