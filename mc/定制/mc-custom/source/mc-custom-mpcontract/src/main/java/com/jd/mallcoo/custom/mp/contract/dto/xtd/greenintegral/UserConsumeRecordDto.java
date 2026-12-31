package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

public class UserConsumeRecordDto extends BaseEntityDto {
    /**
     * 集团ID
     */
    @JsonProperty(value = "GroupId")
    private Long groupId;
    /**
     * 商场名称
     */
    @JsonProperty(value = "MallName")
    private String mallName;
    /**
     * 消费金额
     */
    @JsonProperty(value = "Amount")
    private double amount;
    /**
     * 内部交易编号
     */
    @JsonProperty(value = "TradeID")
    private String tradeID ;
    /**
     * 交易单号
     */
    @JsonProperty(value = "TradeNo")
    private String tradeNo;
    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @JsonProperty(value = "TradeSerialNo")
    private String tradeSerialNo;
    /**
     * 用户ID
     */
    @JsonProperty(value = "UserId")
    private Long userId;
    /**
     * 会员卡号
     */
    @JsonProperty(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @JsonProperty(value = "Mobile")
    private String mobile;
    /**
     * 业态ID
     */
    @JsonProperty(value = "CommercialTypeID")
    private Integer commercialTypeID;
    /**
     * 业态名称
     */
    @JsonProperty(value = "CommercialTypeName")
    private String commercialTypeName;

    /**
     * /商家ID
     */
    @JsonProperty(value = "ShopID")
    private Long shopID ;
    /**
     * 商家名称
     */
    @JsonProperty(value = "ShopName")
    private String shopName;
    /**
     *  商户编号（ShopID、ShopCode）
     */
    @JsonProperty(value = "ShopCode")
    private String shopCode ;
    /**
     * 交易时间
     */
    @JsonProperty(value = "TradeTime")
    private String tradeTime;
    /**
     * 消费积分来源
     */
    @JsonProperty(value = "ConsBonusOrigin")
    private Integer consBonusOrigin;
    /**
     * 支付方式
     */
    @JsonProperty(value = "PayType")
    private Integer payType;
    /**
     * 原始数据
     */
    @JsonProperty(value = "RawData")
    private String  rawData;
    /**
     * 积分
     */
    @JsonProperty(value = "Integral")
    private long integral;
    /**
     * 备注
     */
    @JsonProperty(value = "Remarks")
    private String remarks;
    /**
     * 状态
     * -1：领取失败
     * 0:待领取
     * 1：用户领取成功
     * 2：自动礼品成功
     */
    @JsonProperty(value = "Status")
    private int status;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public String getTradeID() {
        return tradeID;
    }

    public void setTradeID(String tradeID) {
        this.tradeID = tradeID;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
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

    public Integer getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public String getRawData() {
        return rawData;
    }

    public void setRawData(String rawData) {
        this.rawData = rawData;
    }
}
