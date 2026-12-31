package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "取消订单请求")
public class CancelOrderRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;
}