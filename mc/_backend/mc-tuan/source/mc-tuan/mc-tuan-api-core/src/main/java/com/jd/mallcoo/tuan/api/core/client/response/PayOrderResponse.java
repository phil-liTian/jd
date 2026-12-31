package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.Map;

@Data
public class PayOrderResponse {
    @Schema(description = "支付单ID")
    @JsonProperty("PayOrderId")
    private String payOrderId;

    @Schema(description = "订单号")
    @JsonProperty("OrderNo")
    private String orderNo;

    @Schema(description = "支付状态")
    @JsonProperty("PayOrderState")
    private Integer payOrderState;

    @Schema(description = "支付金额")
    @JsonProperty("PayOrderAmount")
    private BigDecimal payOrderAmount;

    @Schema(description = "支付开始时间")
    @JsonProperty("StartTime")
    private LocalDateTime startTime;

    @Schema(description = "支付结束时间")
    @JsonProperty("ExpireTime")
    private LocalDateTime expireTime;

    @Schema(description = "可退余额")
    @JsonProperty("RefundableAmonut")
    private BigDecimal refundableAmonut;

    @Schema(description = "集团ID")
    @JsonProperty("ProjectId")
    private long projectId;

    @Schema(description = "商场ID")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "商户ID")
    @JsonProperty("ShopId")
    private long shopId;

    @Schema(description = "订单描述")
    @JsonProperty("OrderDes")
    private String orderDes;

    @Schema(description = "交易发起人")
    @JsonProperty("UserId")
    private long userId;

    @Schema(description = "应用类型（交易中心）")
    @JsonProperty("PayTarget")
    private int payTarget;

    @Schema(description = "支付渠道")
    @JsonProperty("Channel")
    private int channel;

    @Schema(description = "第三方支付单号")
    @JsonProperty("TransactionId")
    private String transactionId;

    @Schema(description = "支付完成时跳转页面")
    @JsonProperty("ReturnUrl")
    private String returnUrl;

    @Schema(description = "支付完成时间")
    @JsonProperty("PaymentTime")
    private LocalDateTime paymentTime;

    @Schema(description = "扩展字段，比如停车的时长等信息序列化后的字符串")
    @JsonProperty("ExtendStr")
    private String extendStr;

    @Schema(description = "折扣信息")
    @JsonProperty("DiscountList")
    private Map<String, BigDecimal> discountList;
}