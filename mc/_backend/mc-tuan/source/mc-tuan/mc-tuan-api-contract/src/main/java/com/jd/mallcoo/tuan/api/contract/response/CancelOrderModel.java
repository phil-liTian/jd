package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class CancelOrderModel {
    /**
     * 订单号
     */
    @Schema(description = "订单号")
    @JsonProperty("OrderId")
    private String orderId;

    /**
     * 订单已取消
     */
    @Schema(description = "订单已取消")
    @JsonProperty("OrderCanceled")
    private boolean orderCanceled;
}
