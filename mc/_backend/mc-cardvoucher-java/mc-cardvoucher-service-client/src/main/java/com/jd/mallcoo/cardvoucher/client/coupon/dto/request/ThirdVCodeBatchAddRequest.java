package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 批量添加第三方验证码请求
 */
@Data
@Accessors(chain = true)
public class ThirdVCodeBatchAddRequest {
    private Long mallId;
    private Long ruleId;
    private List<String> vCodes;
}