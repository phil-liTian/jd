package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.math.BigDecimal;

public class CreatePayOrderResponse {
    public CreatePayOrderResponse(long orderID, String orderNo, Integer orderStatus, String payOrderID, BigDecimal amount) {
        this.orderID = orderID;
        this.orderNo = orderNo;
        this.orderStatus = orderStatus;
        this.payOrderID = payOrderID;
        this.amount = amount;
    }
    public CreatePayOrderResponse(long orderID, String orderNo, Integer orderStatus, String payOrderID, Double amount) {
        this.orderID = orderID;
        this.orderNo = orderNo;
        this.orderStatus = orderStatus;
        this.payOrderID = payOrderID;
        if(amount!=null){
            this.amount = BigDecimal.valueOf(amount);
        }
    }
    private long orderID;
    private Integer orderStatus;
    private String orderNo;
    private String payOrderID;
    private BigDecimal amount;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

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
