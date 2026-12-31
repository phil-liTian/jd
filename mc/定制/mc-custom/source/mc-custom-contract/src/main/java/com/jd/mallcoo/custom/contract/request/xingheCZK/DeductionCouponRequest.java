package com.jd.mallcoo.custom.contract.request.xingheCZK;

import java.math.BigDecimal;
import java.util.List;

public class DeductionCouponRequest {
    public DeductionCouponRequest(){

    }
    public DeductionCouponRequest(long mallID, long userID){
        this.mallID = mallID;
        this.userID = userID;
    }
    public DeductionCouponRequest(long mallID, long userID, long orderID, String orderNo, String name, long ruleID, String vCode){

        this.mallID = mallID;
        this.userID = userID;
        this.orderID = orderID;
        this.orderNo = orderNo;

    }
    private long mallID;
    private long userID;
    private long orderID;
    private String orderNo;
    private BigDecimal amount;

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    private List<DeductionCouponModel> couponModels;

    public List<DeductionCouponModel> getCouponModels() {
        return couponModels;
    }

    public void setCouponModels(List<DeductionCouponModel> couponModels) {
        this.couponModels = couponModels;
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


    public static class DeductionCouponModel {
        private String name;
        private long ruleID;
        private String ruleNo;

        private String vCode;

        public String getRuleNo() {
            return ruleNo;
        }

        public void setRuleNo(String ruleNo) {
            this.ruleNo = ruleNo;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public long getRuleID() {
            return ruleID;
        }

        public void setRuleID(long ruleID) {
            this.ruleID = ruleID;
        }

        public String getvCode() {
            return vCode;
        }

        public void setvCode(String vCode) {
            this.vCode = vCode;
        }
    }
}
