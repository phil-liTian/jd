package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 分帐单信息
 */
@Data
public class SharePaymentOrderResponse {

    /**
     * 支付中心分账订单ID
     */
    @JsonProperty("PayShareOrderId")
    private String payShareOrderId;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;
}
