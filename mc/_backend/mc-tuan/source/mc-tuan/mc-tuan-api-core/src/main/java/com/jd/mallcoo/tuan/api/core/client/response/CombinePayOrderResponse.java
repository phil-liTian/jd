package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.SubPaymentOrderResponse;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class CombinePayOrderResponse extends PayOrderResponse {
    @Schema(description = "支付单列表")
    @JsonProperty("PaymentOrderList")
    private List<SubPaymentOrderResponse> paymentOrderList;
}
