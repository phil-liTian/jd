package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "预约租借模型")
public class BookLeaseModel {

    @JsonProperty("OrderID")
    @Schema(description = "订单ID")
    private Long orderID;

    @JsonProperty("PayOrderID")
    @Schema(description = "支付单ID")
    private String payOrderID;

    @JsonProperty("Address")
    @Schema(description = "租借地点")
    private String address;

    @JsonProperty("TakeTime")
    @Schema(description = "领取时间")
    private String takeTime;

    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    @JsonProperty("PaySuccess")
    @Schema(description = "1无需支付 0需要支付")
    private Integer paySuccess;
}