package com.jd.mallcoo.custom.contract.base.discount;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
public  class GetStandardRightsRequest extends  DiscountRuleModel{
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     *
     */
    @JsonProperty("BusiType")
    private int busiType;

    @JsonProperty("BusiID")
    private String busiID;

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

    @JsonProperty("Bonus")
    private double bonus;

    @JsonProperty("OrderId")
    private long orderId;

    @JsonProperty("ParkID")
    private long ParkId;

    @JsonProperty("NeedPayAmount")
    private double needPayAmount;

    @JsonProperty("ParkingMinutes")
    private int parkingMinutes;

    @JsonProperty("OrderRecord")
    private String orderRecord;

    @JsonProperty("DiscountName")
    private String discountName;

    @JsonProperty("ExtendFields")
    private String extendFields;

    @JsonProperty("ShopID")
    private long shopId;

    @JsonProperty("BuyCount")
    private int buyCount;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getBusiType() {
        return busiType;
    }

    public void setBusiType(int busiType) {
        this.busiType = busiType;
    }

    public String getBusiID() {
        return busiID;
    }

    public void setBusiID(String busiID) {
        this.busiID = busiID;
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

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
    }

    public long getParkId() {
        return ParkId;
    }

    public void setParkId(long parkId) {
        ParkId = parkId;
    }

    public double getNeedPayAmount() {
        return needPayAmount;
    }

    public void setNeedPayAmount(double needPayAmount) {
        this.needPayAmount = needPayAmount;
    }

    public int getParkingMinutes() {
        return parkingMinutes;
    }

    public void setParkingMinutes(int parkingMinutes) {
        this.parkingMinutes = parkingMinutes;
    }

    public String getOrderRecord() {
        return orderRecord;
    }

    public void setOrderRecord(String orderRecord) {
        this.orderRecord = orderRecord;
    }

    public String getDiscountName() {
        return discountName;
    }

    public void setDiscountName(String discountName) {
        this.discountName = discountName;
    }

    public String getExtendFields() {
        return extendFields;
    }

    public void setExtendFields(String extendFields) {
        this.extendFields = extendFields;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public int getBuyCount() {
        return buyCount;
    }

    public void setBuyCount(int buyCount) {
        this.buyCount = buyCount;
    }
}
