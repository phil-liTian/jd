package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

@EqualsAndHashCode(callSuper = true)
@Data
@Schema(description = "申请退款请求")
public class ApplyRequest extends UserRequestBase {

    @JsonProperty("OrderId")
    @Schema(description = "订单号")
    private String orderId;

    @JsonProperty("OrderItemId")
    @Schema(description = "订单详情号")
    private String orderItemId;

    @JsonProperty("RefundReason")
    @Schema(description = "退款理由")
    private String refundReason;

    @JsonProperty("RefundNum")
    private Integer refundNum;

    @JsonProperty("RefundOrderId")
    private String refundOrderId;
}
