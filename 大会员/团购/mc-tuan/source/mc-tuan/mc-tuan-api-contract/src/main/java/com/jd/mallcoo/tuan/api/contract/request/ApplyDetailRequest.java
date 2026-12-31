package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

@EqualsAndHashCode(callSuper = true)
@Data
public class ApplyDetailRequest extends UserRequestBase {
    /**
     * 订单号
     */
    @Schema(description = "订单号")
    @JsonProperty("OrderId")
    private String orderId;

    /**
     * 订单详情号
     */
    @Schema(description = "订单详情号")
    @JsonProperty("RefundOrderId")
    private String refundOrderId;
}
