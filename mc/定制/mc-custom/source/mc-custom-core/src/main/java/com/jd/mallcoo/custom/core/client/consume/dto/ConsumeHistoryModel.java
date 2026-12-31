package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
public class ConsumeHistoryModel {
    /**
     * 消费ID
     */
    @ApiModelProperty(value = "消费ID", name = "ID")
    @JsonProperty("Id")
    private long ID ;
    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", name = "mallId")
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", name = "userId")
    @JsonProperty("UserID")
    private long userId ;
    /**
     * 会员卡No
     */
    @ApiModelProperty(value = "会员卡No", name = "cardNo")
    @JsonProperty("CardNo")
    private String cardNo ;

    /**
     * 用户手机
     */
    @ApiModelProperty(value = "用户手机", name = "mobile")
    @JsonProperty("Mobile")
    private String mobile ;

    /**
     * 商家ID
     */
    @ApiModelProperty(value = "商家ID", name = "shopId")
    @JsonProperty("ShopID")
    private long shopId ;
    /**
     * 商家名称
     */
    @ApiModelProperty(value = "商家名称", name = "shopName")
    @JsonProperty("ShopName")
    private String shopName ;
    /**
     * 商户编号（ShopID、ShopCode）
     */
    @ApiModelProperty(value = "商户编号", name = "shopCode")
    @JsonProperty("ShopCode")
    private String shopCode ;
    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额", name = "amount")
    @JsonProperty("Amount")
    private double amount ;

    /**
     * 交易流水号
     */
    @ApiModelProperty(value = "交易流水号", name = "tradeSerialNo")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo ;
    /**
     * 交易单号
     */
    @ApiModelProperty(value = "交易单号", name = "tradeNo")
    @JsonProperty("TradeNO")
    private String tradeNo ;
    /**
     * 内部交易单号
     */
    @ApiModelProperty(value = "内部交易单号", name = "tradeId")
    @JsonProperty("TradeID")
    private String tradeId ;
    /**
     * 设备ID
     */
    @ApiModelProperty(value = "设备ID", name = "deviceId")
    @JsonProperty("DeviceID")
    private String deviceId ;
    /**
     * 交易时间
     */
    @ApiModelProperty(value = "交易时间", name = "tradeTime")
    @JsonProperty("TradeTime")
    private String tradeTime ;
    /**
     * 记录创建时间
     */
    @ApiModelProperty(value = "记录创建时间", name = "createTime")
    @JsonProperty("CreateTime")
    private String createTime ;
    /**
     * 积分
     */
    @ApiModelProperty(value = "积分", name = "bonus")
    @JsonProperty("Bonus")
    private double bonus ;
    /**
     *  Sku List
     */
    @ApiModelProperty(value = "Sku List", name = "consumeSkuList")
    @JsonProperty("ConsumeSkuList")
    private List<ConsumeSkuCModel> consumeSkuList ;
    /**
     * Pay List
     */
    @ApiModelProperty(value = "Pay List", name = "consumePayList")
    @JsonProperty("ConsumePayList")
    private List<ConsumePayCModel> consumePayList ;
    /**
     * Promotion List
     */
    @ApiModelProperty(value = "Promotion List", name = "consumePromotionList")
    @JsonProperty("ConsumePromotionList")
    private List<ConsumePromotionCModel> consumePromotionList ;
    /**
     * 订单总金额
     */
    @ApiModelProperty(value = "订单总金额", name = "totalAmount")
    @JsonProperty("TotalAmount")
    private double totalAmount ;
    /**
     * 优惠金额
     */
    @ApiModelProperty(value = "优惠金额", name = "promotionAmount")
    @JsonProperty("PromotionAmount")
    private double promotionAmount ;
    /**
     * 预留拓展字段
     */
    @ApiModelProperty(value = "预留拓展字段", name = "other")
    @JsonProperty("Other")
    private String other ;

    /**
     * 积分审核状态
     */
    @ApiModelProperty(value = "积分审核状态", name = "auditStatus")
    @JsonProperty("AuditStatus")
    private Integer auditStatus ;

    /**
     * 数据状态
     */
    @ApiModelProperty(value = "数据状态", name = "dataStatus")
    @JsonProperty("DataStatus")
    private Integer dataStatus;

    /**
     * 订单总金额
     */
    @ApiModelProperty(value = "实际消费金额", name = "RealAmount")
    @JsonProperty("RealAmount")
    private double realAmount ;

    /**
     * 订单总金额
     */
    @ApiModelProperty(value = "退货金额", name = "ReturnAmount")
    @JsonProperty("ReturnAmount")
    private double returnAmount ;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注", name = "Desc")
    @JsonProperty("Desc")
    private String  desc;

    /**
     * 支付方式
     */
    @ApiModelProperty(value = "支付方式", name = "PayType")
    @JsonProperty("PayType")
    private Integer  payType;

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public double getRealAmount() {
        return realAmount;
    }

    public void setRealAmount(double realAmount) {
        this.realAmount = realAmount;
    }

    public double getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(double returnAmount) {
        this.returnAmount = returnAmount;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Integer getDataStatus() {
        return dataStatus;
    }

    public void setDataStatus(Integer dataStatus) {
        this.dataStatus = dataStatus;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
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

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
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

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(String tradeTime) {
        this.tradeTime = tradeTime;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public List<ConsumeSkuCModel> getConsumeSkuList() {
        return consumeSkuList;
    }

    public void setConsumeSkuList(List<ConsumeSkuCModel> consumeSkuList) {
        this.consumeSkuList = consumeSkuList;
    }

    public List<ConsumePayCModel> getConsumePayList() {
        return consumePayList;
    }

    public void setConsumePayList(List<ConsumePayCModel> consumePayList) {
        this.consumePayList = consumePayList;
    }

    public List<ConsumePromotionCModel> getConsumePromotionList() {
        return consumePromotionList;
    }

    public void setConsumePromotionList(List<ConsumePromotionCModel> consumePromotionList) {
        this.consumePromotionList = consumePromotionList;
    }

    public double getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(double totalAmount) {
        this.totalAmount = totalAmount;
    }

    public double getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(double promotionAmount) {
        this.promotionAmount = promotionAmount;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }
}
