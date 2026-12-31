package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.OrderItemDetailDto;
import com.jd.mallcoo.tuan.api.contract.dto.RefundOrderDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class RefundDetailModel {
    /**
     * 订单详情
     */
    @Schema(description = "订单详情")
    @JsonProperty("OrderItemDetail")
    private OrderItemDetailDto orderItemDetail;

    /**
     * 退款记录
     */
    @Schema(description = "退款记录")
    @JsonProperty("RefundOrder")
    private RefundOrderDto refundOrder;

    /**
     * 客服电话
     */
    @Schema(description = "客服电话")
    @JsonProperty("Phone")
    private String phone;

    /**
     * 支付中心支付单是否已创建
     */
    @Schema(description = "支付中心支付单是否已创建")
    @JsonProperty("PayOrderCreated")
    private Boolean payOrderCreated;
}
