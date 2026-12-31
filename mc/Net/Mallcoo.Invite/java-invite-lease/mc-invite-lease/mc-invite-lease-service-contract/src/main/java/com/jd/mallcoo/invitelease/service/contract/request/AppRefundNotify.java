package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.invitelease.common.utils.MultiFormatLocalDateTimeDeserializer;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 支付中心退款通知请求
 */
public class AppRefundNotify {

    //
    // 摘要:
    //     支付中心退款单ID
    @JsonProperty("RefundId")
    private String refundId;

    //
    // 摘要:
    //     退款单号
    @JsonProperty("RefundNo")
    private String refundNo;

    //
    // 摘要:
    //     第三方退款单号
    @JsonProperty("TransactionId")
    private String transactionId;

    //
    // 摘要:
    //     退款时间
    @JsonProperty("RefundTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime refundTime;

    //
    // 摘要:
    //     退款是否成功
    @JsonProperty("Success")
    private boolean success;

    //
    // 摘要:
    //     退款失败原因
    @JsonProperty("ErrMsg")
    private String ErrMsg;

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

    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getErrMsg() {
        return ErrMsg;
    }

    public void setErrMsg(String errMsg) {
        ErrMsg = errMsg;
    }
}
