package com.jd.mallcoo.mp.common.client.catering.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取订单规则请求
 * 对应 C#: GetOrderRulesRequest
 */
@Data
@Accessors(chain = true)
public class GetOrderRulesRequest {
    
    /** 商场ID */
    private Long mallID;
}