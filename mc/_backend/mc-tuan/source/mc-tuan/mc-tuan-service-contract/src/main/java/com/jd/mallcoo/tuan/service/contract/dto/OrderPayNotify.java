package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class OrderPayNotify {

    /**
     * 支付单号
     */
    @JsonProperty("PayOrderId")
    @Schema(description = "支付单号")
    private String payOrderId;

    /**
     * 支付单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "支付单号")
    private String orderNo;

    /**
     * 支付金额
     */
    @JsonProperty("Amount")
    @Schema(description = "支付金额")
    private BigDecimal amount;

    /**
     * 支付渠道 1微信公众号支付 2支付宝收银台支付 3微信APP支付 4支付宝APP支付
     */
    @JsonProperty("PayChannel")
    @Schema(description = "支付渠道 1微信公众号支付 2支付宝收银台支付 3微信APP支付 4支付宝APP支付")
    private Integer payChannel;

    /**
     * 第三方支付单号
     */
    @JsonProperty("TransactionId")
    @Schema(description = "第三方支付单号")
    private String transactionId;
}
