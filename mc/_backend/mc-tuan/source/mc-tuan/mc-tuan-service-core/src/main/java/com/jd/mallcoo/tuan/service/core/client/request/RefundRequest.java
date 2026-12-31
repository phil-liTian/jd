package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 退款请求参数
 */
@Data
public class RefundRequest {

    /**
     * 退款单号
     */
    @JsonProperty("RefundNo")
    @Schema(description = "退款单号")
    private String refundNo;

    /**
     * 支付单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "支付单号")
    private String orderNo;

    /**
     * 退款金额
     */
    @JsonProperty("Amount")
    @Schema(description = "退款金额")
    private BigDecimal amount;

    /**
     * 操作员用户ID
     */
    @JsonProperty("OperatorUserId")
    @Schema(description = "操作员用户ID")
    private Long operatorUserId;

    /**
     * 操作员名字
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作员名字")
    private String operatorName;

    /**
     * 退款原因
     */
    @JsonProperty("RefundDes")
    @Schema(description = "退款原因")
    private String refundDes;

    /**
     * 发起退款的应用ID
     */
    @JsonProperty("AppId")
    @Schema(description = "发起退款的应用ID")
    private Integer appId;
}
