package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "查询订单待支付状态返回值")
public class LeaseStatusModel {

    @JsonProperty("Address")
    @Schema(description = "租借地点")
    private String address;

    @JsonProperty("AddressId")
    @Schema(description = "地址ID")
    private String addressId;

    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    @JsonProperty("Status")
    @Schema(description = "订单状态")
    private Integer status;
}