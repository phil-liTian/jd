package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "查询订单信息接口返回")
public class LeaseResultModel extends LeaseStatusModel {

    @JsonProperty("OrderID")
    @Schema(description = "订单ID")
    private Long orderID;

    @JsonProperty("PayOrderID")
    @Schema(description = "支付单ID")
    private String payOrderID;

    @JsonProperty("TakeTime")
    @Schema(description = "领取时间")
    private String takeTime;

    @JsonProperty("ServiceTel")
    @Schema(description = "客服电话")
    private String serviceTel;
}