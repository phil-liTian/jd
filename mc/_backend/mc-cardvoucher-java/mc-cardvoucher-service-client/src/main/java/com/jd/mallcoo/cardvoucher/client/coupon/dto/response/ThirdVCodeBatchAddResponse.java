package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 批量添加第三方验证码响应
 */
@Data
@Accessors(chain = true)
public class ThirdVCodeBatchAddResponse {
    private Boolean success;
    private Integer successCount;
    private Integer failCount;
}