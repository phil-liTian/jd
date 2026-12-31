package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

public  class  RefundNotifyDto{
    private String RefundId;
    private String RefundNo;
    private String TransactionId;
    private String RefundTime;
    private Boolean Success;
    private String ErrMsg;

    public String getRefundId() {
        return RefundId;
    }

    public void setRefundId(String refundId) {
        RefundId = refundId;
    }

    public String getRefundNo() {
        return RefundNo;
    }

    public void setRefundNo(String refundNo) {
        RefundNo = refundNo;
    }

    public String getTransactionId() {
        return TransactionId;
    }

    public void setTransactionId(String transactionId) {
        TransactionId = transactionId;
    }

    public String getRefundTime() {
        return RefundTime;
    }

    public void setRefundTime(String refundTime) {
        RefundTime = refundTime;
    }

    public Boolean getSuccess() {
        return Success;
    }

    public void setSuccess(Boolean success) {
        Success = success;
    }

    public String getErrMsg() {
        return ErrMsg;
    }

    public void setErrMsg(String errMsg) {
        ErrMsg = errMsg;
    }
}
