package com.jd.mallcoo.custom.contract.request.xingheCZK;

import java.math.BigDecimal;

public class DeductionPointRequest {
    public DeductionPointRequest(){

    }
    public DeductionPointRequest(long mallID, long userID){
        this.mallID = mallID;
        this.userID = userID;
    }
    public DeductionPointRequest(long mallID, long userID, long orderID, double useBonus, String orderNo){

        this.mallID = mallID;
        this.userID = userID;
        this.orderID = orderID;
        this.useBonus = useBonus;
        this.orderNo = orderNo;
    }
    private long mallID;
    private long userID;
    private double useBonus;
    private long orderID;
    private String orderNo;
    private BigDecimal amount;

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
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
}
