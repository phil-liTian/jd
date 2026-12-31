package com.jd.mallcoo.custom.contract.dto.wuyue;

import java.math.BigDecimal;

public class PayOfApplyResponse {
    public PayOfApplyResponse(long orderID, String orderNo, String payOrderID, BigDecimal amount) {
        this.orderID = orderID;
        this.orderNo = orderNo;
        this.payOrderID = payOrderID;
        this.amount = amount;
    }
    private long orderID;
    private String orderNo;
    private String payOrderID;
    private BigDecimal amount;

    public long getOrderID() {
        return orderID;
    }

    public void setOrderID(long orderID) {
        this.orderID = orderID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }
}
