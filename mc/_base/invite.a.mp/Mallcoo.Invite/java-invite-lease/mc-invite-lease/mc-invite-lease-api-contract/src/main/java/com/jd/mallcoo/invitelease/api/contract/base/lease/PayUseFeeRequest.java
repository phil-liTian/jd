package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "支付使用费请求")
public class PayUseFeeRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("AddressId")
    @Schema(description = "领取地点")
    private String addressId;

    @JsonProperty("UseMoney")
    @Schema(description = "使用费")
    private Double useMoney;

    @JsonProperty("OverMoney")
    @Schema(description = "超时费")
    private Double overMoney;

    @JsonProperty("UseBonus")
    @Schema(description = "使用积分")
    private Double useBonus;

    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    @JsonProperty("Bous2Money")
    @Schema(description = "积分转金额")
    private Double bous2Money;

    @JsonProperty("LID")
    @Schema(description = "货物ID")
    private Long lID;

    @JsonProperty("Count")
    @Schema(description = "数量")
    private Integer count;

    @JsonProperty("CallbackUrl")
    @Schema(description = "支付成功URL")
    private String callbackUrl;
}