package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.contract.request.consume.ConsumePayCModel;
import com.jd.mallcoo.crm.enums.BonusActionEnum;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Map;

public class BonusCenterEntity {
    private Long groupID;
    private Long bonusPoolID;
    private Long memberPoolID;
    private Long projectID;
    private Long shopID;
    private Long userID;
    private BonusActionEnum BonusAction;
    private String refId;
    private String consumeRefId;
    private String reason;
    private BigDecimal bonus;
    private BigDecimal cost;
    private String tradeSerialNo;
    private LocalDateTime bonusTime;
    private Long creatorID;
    private String creator;
    private Boolean isOnlyCheck;
    private String shopCode;
    private String deviceID;
    private String other;
    private String channel1;
    private String channel2;
    private String channel3;
    private Map<Integer, List<String>> dicExternalSystemType;
    private String businessSourceID;
    private String businessSourceData;
    private Integer consBonusOrigin;
    private Long cardTypeId;
    /**
     * 应用渠道ID
     */
    private String appChannelId;

    /**
     * 应用渠道名称
     */
    private String appChannelName;
    /**
     * 交易单号
     */
    private String tradeNo;
    /**
     * 交易时间
     */
    private LocalDateTime tradeTime;
    /**
     * 购物小票列表
     */
    private List<String> consumePhotoList;

    /**
     * 积分过期时间
     */
    private LocalDateTime BonusClearTime;

    /**
     * 支付明细
     */
    private List<ConsumePayCModel> consumePay;

    public LocalDateTime getBonusClearTime() {
        return BonusClearTime;
    }

    public void setBonusClearTime(LocalDateTime bonusClearTime) {
        BonusClearTime = bonusClearTime;
    }

    public String getRollBackRefID() {
        return rollBackRefID;
    }

    public void setRollBackRefID(String rollBackRefID) {
        this.rollBackRefID = rollBackRefID;
    }

    private String rollBackRefID;

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public Long getBonusPoolID() {
        return bonusPoolID;
    }

    public void setBonusPoolID(Long bonusPoolID) {
        this.bonusPoolID = bonusPoolID;
    }

    public Long getMemberPoolID() {
        return memberPoolID;
    }

    public void setMemberPoolID(Long memberPoolID) {
        this.memberPoolID = memberPoolID;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public BonusActionEnum getBonusAction() {
        return BonusAction;
    }

    public void setBonusAction(BonusActionEnum bonusAction) {
        BonusAction = bonusAction;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refid) {
        this.refId = refid;
    }

    public String getConsumeRefId() {
        return consumeRefId;
    }

    public void setConsumeRefId(String consumeRefId) {
        this.consumeRefId = consumeRefId;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getCost() {
        return cost;
    }

    public void setCost(BigDecimal cost) {
        this.cost = cost;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public Long getCreatorID() {
        return creatorID;
    }

    public void setCreatorID(Long creatorID) {
        this.creatorID = creatorID;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public Boolean isOnlyCheck() {
        return isOnlyCheck;
    }

    public void setOnlyCheck(Boolean onlyCheck) {
        isOnlyCheck = onlyCheck;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getDeviceID() {
        return deviceID;
    }

    public void setDeviceID(String deviceID) {
        this.deviceID = deviceID;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getChannel1() {
        return channel1;
    }

    public void setChannel1(String channel1) {
        this.channel1 = channel1;
    }

    public String getChannel2() {
        return channel2;
    }

    public void setChannel2(String channel2) {
        this.channel2 = channel2;
    }

    public String getChannel3() {
        return channel3;
    }

    public void setChannel3(String channel3) {
        this.channel3 = channel3;
    }

    public Map<Integer, List<String>> getDicExternalSystemType() {
        return dicExternalSystemType;
    }

    public void setDicExternalSystemType(Map<Integer, List<String>> dicExternalSystemType) {
        this.dicExternalSystemType = dicExternalSystemType;
    }

    public String getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(String businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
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

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public List<ConsumePayCModel> getConsumePay() {
        return this.consumePay;
    }

    public void setConsumePay(List<ConsumePayCModel> consumePay) {
        this.consumePay = consumePay;
    }
}
