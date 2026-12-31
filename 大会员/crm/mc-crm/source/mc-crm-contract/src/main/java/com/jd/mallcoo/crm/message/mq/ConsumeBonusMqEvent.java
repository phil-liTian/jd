package com.jd.mallcoo.crm.message.mq;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-08-26
 */
public class ConsumeBonusMqEvent extends BaseMqMsg {
    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 外部单据号,积分操作关联业务唯一ID
     */
    private String refId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 本次获取积分（变更积分）
     */
    private BigDecimal updatedBonus;

    /**
     * 变更后积分
     */
    private BigDecimal currentBonus;

    /**
     * 积分时间（产生积分业务的时间）
     */
    private LocalDateTime changeTime;

    /**
     * 商家ID
     */
    private Long shopId;

    /**
     * 消费金额
     */
    private BigDecimal amount;

    /**
     * 消费表的内部交易编号
     */
    private String tradeId;

    /**
     * 交易单号
     */
    private String tradeNo;

    /**
     * 交易流水号
     */
    private String tradeSerialNo;

    /**
     * 设备ID
     */
    private String deviceId;

    /**
     * 交易时间
     */
    private LocalDateTime tradeTime;

    /**
     * 消费积分来源
     */
    private Integer consBonusOrigin;

    /**
     * 应用渠道ID
     */
    private String appChannelId;

    /**
     * 应用渠道名称
     */
    private String appChannelName;

    /**
     * 描述
     */
    private String remark;

    /**
     * 业务来源ID
     */
    private String businessSourceId;

    /**
     * 业务来源自定义数据
     */
    private String businessSourceData;

    /**
     * 会员卡当前卡等级ID(积分前会员等级)
     */
    private Long cardTypeId;

    /**
     * 购物小票列表
     */
    private List<String> consumePhotoList;

    /**
     * 基础积分
     */
    private BigDecimal basicConsumeBonus;

    /**
     * 命中消费活动规则2
     */
    private List<BonusActivityRuleInfoMqEvent> bonusActivityRuleInfoList;

    public List<BonusActivityRuleInfoMqEvent> getBonusActivityRuleInfoList() {
        return bonusActivityRuleInfoList;
    }

    public void setBonusActivityRuleInfoList(List<BonusActivityRuleInfoMqEvent> bonusActivityRuleInfoList) {
        this.bonusActivityRuleInfoList = bonusActivityRuleInfoList;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public BigDecimal getUpdatedBonus() {
        return updatedBonus;
    }

    public void setUpdatedBonus(BigDecimal updatedBonus) {
        this.updatedBonus = updatedBonus;
    }

    public BigDecimal getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(BigDecimal currentBonus) {
        this.currentBonus = currentBonus;
    }

    public LocalDateTime getChangeTime() {
        return changeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        this.changeTime = changeTime;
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

    public BigDecimal getBasicConsumeBonus() {
        return basicConsumeBonus;
    }

    public void setBasicConsumeBonus(BigDecimal basicConsumeBonus) {
        this.basicConsumeBonus = basicConsumeBonus;
    }
}
