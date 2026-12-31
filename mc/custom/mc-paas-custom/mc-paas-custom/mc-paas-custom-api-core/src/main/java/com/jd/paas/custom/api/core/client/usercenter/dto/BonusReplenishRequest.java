package com.jd.paas.custom.api.core.client.usercenter.dto;

/**
 * @Author penghaiqing3
 * @Date 2025/7/15 14:04
 * @Desc TODO
 */
public class BonusReplenishRequest {

    /**
     * 收银方式：1：统一收银；0：非统一收银
     */
    private Integer paymentType;
    private String orderNo;
    private Double amount;
    private String shopNo;
    private String tradeTime;
    /**
     *  会员卡号
     */
    private String strMemberCode;
    /**
     * 商场编号
     */
    private String strMallId;

    private String cardNo;

    public Integer getPaymentType() {
        return paymentType;
    }

    public void setPaymentType(Integer paymentType) {
        this.paymentType = paymentType;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public String getShopNo() {
        return shopNo;
    }

    public void setShopNo(String shopNo) {
        this.shopNo = shopNo;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getStrMemberCode() {
        return strMemberCode;
    }

    public void setStrMemberCode(String strMemberCode) {
        this.strMemberCode = strMemberCode;
    }

    public String getStrMallId() {
        return strMallId;
    }

    public void setStrMallId(String strMallId) {
        this.strMallId = strMallId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
