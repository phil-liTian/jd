package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.tuan.service.contract.deserializer.FlexibleLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 支付中心退款通知应用系统参数
 */
@Data
public class AppRefundNotify {

    /**
     * 支付中心退款单ID
     */
    @JsonProperty("RefundId")
    @Schema(description = "支付中心退款单ID")
    private String refundId;

    /**
     * 退款单号
     */
    @JsonProperty("RefundNo")
    @Schema(description = "退款单号")
    private String refundNo;

    /**
     * 第三方退款单号
     */
    @JsonProperty("TransactionId")
    @Schema(description = "第三方退款单号")
    private String transactionId;

    /**
     * 退款时间
     */
    @JsonProperty("RefundTime")
    @Schema(description = "退款时间")
    @JsonDeserialize(using = FlexibleLocalDateTimeDeserializer.class)
    private LocalDateTime refundTime;

    /**
     * 退款是否成功
     */
    @JsonProperty("Success")
    @Schema(description = "退款是否成功")
    private Boolean success;

    /**
     * 退款失败原因
     */
    @JsonProperty("ErrMsg")
    @Schema(description = "退款失败原因")
    private String errMsg;
}
