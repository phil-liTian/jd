package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 消费积分数据
 * @author liuxiaoqing45
 * @date 2022-08-04
 */
@Document(collection = "UserConsumeRecord")
public class UserConsumeRecord extends BaseIDEntity {
    /**
     * 集团ID
     */
    @Field(value = "GroupId")
    private Long groupId;
    /**
     * 商场名称
     */
    @Field(value = "MallName")
    private String mallName;
    /**
     * 消费金额
     */
    @Field(value = "Amount")
    private double amount;
    /**
     * 内部交易编号
     */
    @Field(value = "TradeID")
    private String tradeID ;
    /**
     * 交易单号
     */
    @Field(value = "TradeNo")
    private String tradeNo;
    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @Field(value = "TradeSerialNo")
    private String tradeSerialNo;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    /**
     * 业态ID
     */
    @Field(value = "CommercialTypeID")
    private Integer commercialTypeID;
    /**
     * 业态名称
     */
    @Field(value = "CommercialTypeName")
    private String commercialTypeName;

    /**
     * /商家ID
     */
    @Field(value = "ShopID")
    private Long shopID ;
    /**
     * 商家名称
     */
    @Field(value = "ShopName")
    private String shopName;
    /**
     *  商户编号（ShopID、ShopCode）
     */
    @Field(value = "ShopCode")
    private String shopCode ;
    /**
     * 交易时间
     */
    @Field(value = "TradeTime")
    private String tradeTime;
    /**
     * 消费积分来源
     */
    @Field(value = "ConsBonusOrigin")
    private Integer consBonusOrigin;
    /**
     * 支付方式
     */
    @Field(value = "PayType")
    private Integer payType;
    /**
     * 原始数据
     */
    @Field(value = "RawData")
    private String  rawData;
    /**
     * 积分
     */
    @Field(value = "Integral")
    private long integral;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;
    /**
     * 状态
     * -1：领取失败
     * 0:待领取
     * 1：用户领取成功
     * 2：自动礼品成功
     */
    @Field(value = "Status")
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
