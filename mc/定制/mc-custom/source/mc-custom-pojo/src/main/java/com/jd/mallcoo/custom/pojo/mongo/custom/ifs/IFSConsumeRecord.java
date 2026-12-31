package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * ISF 会员消费记录
 */
@Document(collection = "IFSConsumeRecord")
public class IFSConsumeRecord extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userId;
    /**
     * 会员卡No
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 用户手机
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 用户姓名
     */
    @Field("UserName")
    private String userName;
    /**
     * 卡等级ID
     */
    @Field("CardTypeID")
    private long cardTypeId;
    /**
     * 卡等级名称
     */
    @Field("CardTypeName")
    private String cardTypeName;
    /**
     * 客户经理ID
     */
    @Field("ManagerID")
    private Long managerId;
    /**
     * 客户经理账号
     */
    @Field("CmsUserName")
    private String cmsUserName;
    /**
     * 客户经理姓名
     */
    @Field("ManagerRealName")
    private String managerRealName;
    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;
    /**
     * 商家名称
     */
    @Field("ShopName")
    private String shopName;
    /**
     * 业态名称
     */
    @Field("CommercialTypeName")
    private String commercialTypeName;
    /**
     * 消费时间
     */
    @Field("TradeTime")
    private LocalDateTime tradeTime;
    /**
     * 积分金额
     */
    @Field("Amount")
    private Double amount;
    /**
     * 积分
     */
    @Field("Bonus")
    private double bonus;
    /**
     * 录入渠道// 枚举类型：ConsBonusOrigin
     */
    @Field("ConsBonusOrigin")
    private int consBonusOrigin;
    /**
     * 录入时间 -- 对应 CreateTime
     */
    @Field("EnterTime")
    private LocalDateTime enterTime;
    /**
     * 交易流水号
     */
    @Field("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 商家ID
     */
    @Field("ShopID")
    private Long shopId;
    /**
     * 业态ID
     */
    @Field("CommercialTypeID")
    private Integer commercialTypeID;
    /**
     * 交易单号
     */
    @Field("tradeNo")
    private String tradeNo;
    /**
     * 支付单号
     */
    @Field("PayNo")
    private String payNo;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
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

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public Long getManagerId() {
        return managerId;
    }

    public void setManagerId(Long managerId) {
        this.managerId = managerId;
    }

    public String getCmsUserName() {
        return cmsUserName;
    }

    public void setCmsUserName(String cmsUserName) {
        this.cmsUserName = cmsUserName;
    }

    public String getManagerRealName() {
        return managerRealName;
    }

    public void setManagerRealName(String managerRealName) {
        this.managerRealName = managerRealName;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public int getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(int consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public LocalDateTime getEnterTime() {
        return enterTime;
    }

    public void setEnterTime(LocalDateTime enterTime) {
        this.enterTime = enterTime;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getPayNo() {
        return payNo;
    }

    public void setPayNo(String payNo) {
        this.payNo = payNo;
    }
}
