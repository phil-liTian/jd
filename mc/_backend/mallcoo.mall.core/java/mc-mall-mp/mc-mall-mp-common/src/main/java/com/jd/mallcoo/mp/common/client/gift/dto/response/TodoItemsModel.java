package com.jd.mallcoo.mp.common.client.gift.dto.response;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;


/**
 * @author liuxiaoqing45
 * @date 2025-03-06
 * @description 待办事项
 */
@JsonInclude(JsonInclude.Include.NON_NULL)
public class TodoItemsModel {

    /**
     * 需要处理的退单数量
     */

    @JsonProperty("AuditingRefundOrderCount")
    private long auditingRefundOrderCount;

    /**
     * 地址
     */

    @JsonProperty("RefundOrderListUrl")
    private String refundOrderListUrl;

    public long getAuditingRefundOrderCount() {
        return auditingRefundOrderCount;
    }

    public void setAuditingRefundOrderCount(long auditingRefundOrderCount) {
        this.auditingRefundOrderCount = auditingRefundOrderCount;
    }

    public String getRefundOrderListUrl() {
        return refundOrderListUrl;
    }

    public void setRefundOrderListUrl(String refundOrderListUrl) {
        this.refundOrderListUrl = refundOrderListUrl;
    }
}
