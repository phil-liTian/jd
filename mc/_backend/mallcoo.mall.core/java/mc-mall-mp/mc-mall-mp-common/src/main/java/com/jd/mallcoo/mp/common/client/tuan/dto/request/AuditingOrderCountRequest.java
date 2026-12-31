package com.jd.mallcoo.mp.common.client.tuan.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 审核订单计数请求
 * 对应 C#: Refund.AuditingOrderCountRequest
 */
@Data
@Accessors(chain = true)
public class AuditingOrderCountRequest {
    
    /** 商场ID */
    @JsonProperty("MallId")
    private Long mallId;
}