package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 支付单状态响应参数
 */
@Data
public class PayOrderStatus {
    /**
     * 支付单ID
     */
    @Schema(description = "支付单ID")
    @JsonProperty("PayOrderId")
    private String payOrderId;

    /**
     * 支付状态
     */
    @Schema(description = "支付状态")
    @JsonProperty("PayOrderState")
    private Integer payOrderState;

    /**
     * 支付金额
     */
    @Schema(description = "支付金额")
    @JsonProperty("PayOrderAmount")
    private BigDecimal payOrderAmount;

    /**
     * 支付结束时间
     */
    @Schema(description = "支付结束时间")
    @JsonProperty("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 支付渠道
     */
    @Schema(description = "支付渠道")
    @JsonProperty("Channel")
    private int channel;

    /**
     * 第三方支付单号
     */
    @Schema(description = "第三方支付单号")
    @JsonProperty("TransactionId")
    private String transactionId;

    /**
     * 支付完成时间
     */
    @Schema(description = "支付完成时间")
    @JsonProperty("PaymentTime")
    private LocalDateTime paymentTime;

    /**
     * 支付人ID
     */
    @Schema(description = "支付人ID")
    @JsonProperty("Buyer")
    private String buyer;

    /**
     * 小程序的appid
     */
    @Schema(description = "小程序的appid")
    @JsonProperty("AppId")
    private String appId;
}
