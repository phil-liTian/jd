package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * ISF 会员消费退记录
 */
@Document(collection = "IFSConsumeRefundRecord")
public class IFSConsumeRefundRecord extends BaseIDEntity {

    /**
     * 退积分编号
     */
    @Field("RefundNo")
    private Long refundNo;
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
     * 消费单号
     */
    @Field("TradeSerialNo")
    private String tradeSerialNo;
    /**
     * 消费金额
     */
    @Field("ConsumeAmount")
    private double consumeAmount;
    /**
     * 退积分时间
     */
    @Field("RefundTime")
    private LocalDateTime refundTime;
    /**
     * 退货金额
     */
    @Field("ReturnAmount")
    private double returnAmount;
    /**
     * 应退积分
     */
    @Field("ComsumeBonus")
    private double comsumeBonus;
    /**
     * 实退积分
     */
    @Field("RealBonus")
    private double realBonus;
    /**
     * 退款渠道 枚举类型：ReturnChannelType
     */
    @Field("Channel")
    private int channel;

    public Long getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(Long refundNo) {
        this.refundNo = refundNo;
    }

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

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public double getConsumeAmount() {
        return consumeAmount;
    }

    public void setConsumeAmount(double consumeAmount) {
        this.consumeAmount = consumeAmount;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public double getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(double returnAmount) {
        this.returnAmount = returnAmount;
    }

    public double getComsumeBonus() {
        return comsumeBonus;
    }

    public void setComsumeBonus(double comsumeBonus) {
        this.comsumeBonus = comsumeBonus;
    }

    public double getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(double realBonus) {
        this.realBonus = realBonus;
    }

    public int getChannel() {
        return channel;
    }

    public void setChannel(int channel) {
        this.channel = channel;
    }
}
