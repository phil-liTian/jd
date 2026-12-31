package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.message.model.BonusActivityRuleInfoEvent;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分 API 事件
 *
 * @author yuanchengman
 * @date 2021-08-26
 */
public class ConsumeBonusApiEvent extends BaseApiMsg {
    /**
     * 外单单据号
     */
    @JsonProperty("RefID")
    private String refId;

    /**
     * 用户Id
     */
    @JsonProperty("CardRefID")
    private String userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 本次获取积分（变更积分）
     */
    @JsonProperty("Bonus")
    private Integer updatedBonus;

    /**
     * 变更后积分
     */
    @JsonProperty("CurrentBonus")
    private Integer currentBonus;

    /**
     * 商家ID
     */
    @JsonProperty("ShopID")
    private Long shopId;

    /**
     * 消费金额
     */
    @JsonProperty("Amount")
    private BigDecimal amount;

    /**
     * 消费表的内部交易编号
     */
    @JsonProperty("TradeID")
    private String tradeId;

    /**
     * 交易单号
     */
    @JsonProperty("TradeNo")
    private String tradeNo;

    /**
     * 交易流水号
     */
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 设备ID
     */
    @JsonProperty("DeviceID")
    private String deviceId;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime changeTime;

    /**
     * 交易时间
     */
    @JsonProperty("TradeTime")
    private LocalDateTime tradeTime;

    /**
     * 消费积分来源
     */
    @JsonProperty("ConsBonusOrigin")
    private Integer consBonusOrigin;

    /**
     * 应用渠道ID
     */
    @JsonProperty("AppChannelID")
    private String appChannelId;

    /**
     * 应用渠道名称
     */
    @UrlEncode
    @JsonProperty("AppChannelName")
    private String appChannelName;

    /**
     * 描述
     */
    @UrlEncode
    @JsonProperty("Remark")
    private String remark;

    /**
     * 业务来源ID
     */
    @JsonProperty("BusinessSourceID")
    private String businessSourceId;

    /**
     * 业务来源自定义数据
     */
    @UrlEncode
    @JsonProperty("BusinessSourceData")
    private String businessSourceData;

    /**
     * 会员卡当前卡等级ID(积分前会员等级)
     */
    @JsonProperty("CardTypeID")
    private Long cardTypeId;

    /**
     * 购物小票列表
     */
    @JsonProperty("ConsumePhotoList")
    private List<String> consumePhotoList;

    /**
     * 基础积分
     */
    @JsonProperty("BasicConsumeBonus")
    private Integer basicConsumeBonus;

    /**
     * 命中消费活动规则2
     */
    @JsonProperty("MBonusActivityRuleInfoList")
    private List<BonusActivityRuleInfoApiEvent> bonusActivityRuleInfoList;

    public List<BonusActivityRuleInfoApiEvent> getBonusActivityRuleInfoList() {
        return bonusActivityRuleInfoList;
    }

    public void setBonusActivityRuleInfoList(List<BonusActivityRuleInfoApiEvent> bonusActivityRuleInfoList) {
        this.bonusActivityRuleInfoList = bonusActivityRuleInfoList;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getUpdatedBonus() {
        return updatedBonus;
    }

    public void setUpdatedBonus(Integer updatedBonus) {
        this.updatedBonus = updatedBonus;
    }

    public Integer getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(Integer currentBonus) {
        this.currentBonus = currentBonus;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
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

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public LocalDateTime getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        this.changeTime = changeTime;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public String getAppChannelId() {
        return appChannelId;
    }

    public void setAppChannelId(String appChannelId) {
        this.appChannelId = appChannelId;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public Integer getBasicConsumeBonus() {
        return basicConsumeBonus;
    }

    public void setBasicConsumeBonus(Integer basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }
}
