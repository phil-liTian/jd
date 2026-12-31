package com.jd.mallcoo.mp.common.client.tuan.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 审核订单计数结果
 * 对应 C#: AuditingOrderCountResult
 */
@Data
@Accessors(chain = true)
public class AuditingOrderCountModel {

    @JsonProperty("AuditingOrderCount")
    private Long auditingOrderCount;

    @JsonProperty("RefundOrderListUrl")
    private String refundOrderListUrl;
}