package com.jd.mallcoo.tuan.service.core.client.response;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 退款单响应
 */
public class RefundResponse {

    @Schema(description = "退款单ID")
    @JsonProperty("RefundId")
    private String refundId;

    @Schema(description = "退款单号（业务系统）")
    @JsonProperty("RefundNo")
    private String refundNo;

    @Schema(description = "支付单ID")
    @JsonProperty("PayOrderId")
    private String payOrderId;

    @Schema(description = "退款状态")
    @JsonProperty("RefundState")
    private String refundState;

    @Schema(description = "支付单总金额")
    @JsonProperty("PayOrderAmount")
    private BigDecimal payOrderAmount;

    @Schema(description = "退款金额")
    @JsonProperty("RefundAmount")
    private BigDecimal refundAmount;

    @Schema(description = "退款申请时间")
    @JsonProperty("ApplyTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime applyTime;

    @Schema(description = "退款时间")
    @JsonProperty("RefundTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundTime;

    @Schema(description = "失败原因")
    @JsonProperty("ErrMsg")
    private String errMsg;

    public String getRefundId() {
        return refundId;
    }

    public void setRefundId(String refundId) {
        this.refundId = refundId;
    }

    public String getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(String refundNo) {
        this.refundNo = refundNo;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public String getRefundState() {
        return refundState;
    }

    public void setRefundState(String refundState) {
        this.refundState = refundState;
    }

    public BigDecimal getPayOrderAmount() {
        return payOrderAmount;
    }

    public void setPayOrderAmount(BigDecimal payOrderAmount) {
        this.payOrderAmount = payOrderAmount;
    }

    public BigDecimal getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(BigDecimal refundAmount) {
        this.refundAmount = refundAmount;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }
}
