package com.jd.mallcoo.custom.contract.base.discount;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
public  class DeductStandardRightsRequest extends DiscountRuleModel{
    /**
     * 
     */
    @JsonProperty("MallID")
    private long mallId;

    @JsonProperty("BusiID")
    private String busiId;

    @JsonProperty("BusinessID")
    private String businessId;

    @JsonProperty("ExtendFields")
    private String extendFields;

    @JsonProperty("UID")
    private long userId;

    @JsonProperty("CardNo")
    private String cardNo;

    @JsonProperty("Mobile")
    private String mobile;

    @JsonProperty("RefID")
    private String refId;

    @JsonProperty("CardTitle")
    private String cardTitle;

    @JsonProperty("CardTypeID")
    private long cardTypeId;

    @JsonProperty("ParkID")
    private long parkId;

    @JsonProperty("OrderId")
    private long orderId;

    @JsonProperty("OrderRecord")
    private String orderRecord;

    @JsonProperty("RightID")
    private String rightId;

    @JsonProperty("Amount")
    private double amount;

    @JsonProperty("Minutes")
    private int minutes;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getBusiId() {
        return busiId;
    }

    public void setBusiId(String busiId) {
        this.busiId = busiId;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getExtendFields() {
        return extendFields;
    }

    public void setExtendFields(String extendFields) {
        this.extendFields = extendFields;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public long getParkId() {
        return parkId;
    }

    public void setParkId(long parkId) {
        this.parkId = parkId;
    }

    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
    }

    public String getOrderRecord() {
        return orderRecord;
    }

    public void setOrderRecord(String orderRecord) {
        this.orderRecord = orderRecord;
    }

    public String getRightId() {
        return this.rightId;
    }

    public void setRightId(String rightId) {
        this.rightId = rightId;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public int getMinutes() {
        return minutes;
    }

    public void setMinutes(int minutes) {
        this.minutes = minutes;
    }
}
