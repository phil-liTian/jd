package com.jd.mallcoo.mall.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class AuditingOrderCountModel {


    @JsonProperty("AuditingOrderCount")
    private Long auditingOrderCount;

    @JsonProperty("RefundOrderListUrl")
    private String refundOrderListUrl;
}
