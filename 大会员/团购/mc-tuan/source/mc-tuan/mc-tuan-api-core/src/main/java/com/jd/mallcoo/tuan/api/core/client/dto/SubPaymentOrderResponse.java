package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class SubPaymentOrderResponse {
    @Schema(description = "支付单ID")
    @JsonProperty("PayOrderId")
    private String payOrderId;

    @Schema(description = "订单号")
    @JsonProperty("OrderNo")
    private String orderNo;
}
