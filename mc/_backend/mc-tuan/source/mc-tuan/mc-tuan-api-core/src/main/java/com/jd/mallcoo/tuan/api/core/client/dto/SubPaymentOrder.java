package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class SubPaymentOrder {
    @Schema(description = "商户订单编号")
    @JsonProperty("OrderNo")
    private String orderNo;

    @Schema(description = "商户ID，支持通过shopid自动定位到商户号")
    @JsonProperty("ShopId")
    private long shopId;

    @Schema(description = "订单商户号")
    @JsonProperty("MchId")
    private long mchId;

    @Schema(description = "支付金额")
    @JsonProperty("Amount")
    private BigDecimal amount;

    @Schema(description = "订单标题")
    @JsonProperty("OrderDes")
    private String orderDes;

    @Schema(description = "分账相关描述")
    @JsonProperty("SharingDataExtend")
    private SharingDataExtend sharingDataExtend;

    @Schema(description = "补差相关描述")
    @JsonProperty("SubsidyDataExtend")
    private SubsidyDataExtend subsidyDataExtend;
}
