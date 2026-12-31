package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.SubPaymentOrder;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

@Data
public class CombineOrderRequest extends PayOrderRequest {
    @Schema(description = "订单编号")
    @JsonProperty("CombineOrderNo")
    private String combineOrderNo;

    @Schema(description = "支付总金额")
    @JsonProperty("TotalAmount")
    private BigDecimal totalAmount;

    @Schema(description = "支付单列表")
    @JsonProperty("PaymentOrderList")
    private List<SubPaymentOrder> paymentOrderList;

    /**
     * tracing关键字
     */
    @Override
    public String getSearchKey() {
        return combineOrderNo;
    }
}
