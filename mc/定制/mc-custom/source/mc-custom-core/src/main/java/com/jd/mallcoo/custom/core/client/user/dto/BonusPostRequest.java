package com.jd.mallcoo.custom.core.client.user.dto;

import java.time.LocalDateTime;

/**
 * 修改積分
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class BonusPostRequest {
    private int businessSourceID;
    private int payType;
    private String remark4;
    private String remark3;
    private String remark2;
    private String remark1;
    private Boolean isOnlyCheck;
    private String creator;
    private long creatorID;
    private LocalDateTime bonusTime;
    private String pwd;
    private String other;
    private String reason;
    private String businessSourceData;
    private String bonusChannelName;
    private int bonusAction;
    private String refID;
    private String tradeSerialNo;
    private double cost;
    private double bonus;
    private String deviceID;
    private String shopCode;
    private long shopID;
    private long userID;
    private long mallID;
    private String appChannelName;
    private String appChannelID;
    private int bonusChannel;
    private  Boolean isAsynchronous;
    private LocalDateTime bonusClearTime;

    public BonusPostRequest(){

    }
    public BonusPostRequest(Long mallID, Long userID, Double bonus, String refID, Integer bonusAction, String reason, LocalDateTime bonusTime, Long creatorID) {
        this.mallID = mallID;
        this.userID = userID;
        this.bonus = bonus;
        this.refID = refID;
        this.bonusAction = bonusAction;
        this.reason = reason;
        this.bonusTime = bonusTime;
        this.creatorID = creatorID;
    }


    public int getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public int getPayType() {
        return payType;
    }

    public void setPayType(int payType) {
        this.payType = payType;
    }

    public String getRemark4() {
        return remark4;
    }

    public void setRemark4(String remark4) {
        this.remark4 = remark4;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public Boolean getOnlyCheck() {
        return isOnlyCheck;
    }

    public void setOnlyCheck(Boolean onlyCheck) {
        isOnlyCheck = onlyCheck;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public long getCreatorID() {
        return creatorID;
    }

    public void setCreatorID(long creatorID) {
        this.creatorID = creatorID;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getPwd() {
        return pwd;
    }

    public void setPwd(String pwd) {
        this.pwd = pwd;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public String getBonusChannelName() {
        return bonusChannelName;
    }

    public void setBonusChannelName(String bonusChannelName) {
        this.bonusChannelName = bonusChannelName;
    }

    public int getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(int bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public double getCost() {
        return cost;
    }

    public void setCost(double cost) {
        this.cost = cost;
    }

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public String getDeviceID() {
        return deviceID;
    }

    public void setDeviceID(String deviceID) {
        this.deviceID = deviceID;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }

    public String getAppChannelID() {
        return appChannelID;
    }

    public void setAppChannelID(String appChannelID) {
        this.appChannelID = appChannelID;
    }

    public int getBonusChannel() {
        return bonusChannel;
    }

    public void setBonusChannel(int bonusChannel) {
        this.bonusChannel = bonusChannel;
    }

    public Boolean getAsynchronous() {
        return isAsynchronous;
    }

    public void setAsynchronous(Boolean asynchronous) {
        isAsynchronous = asynchronous;
    }

    public LocalDateTime getBonusClearTime() {
        return bonusClearTime;
    }

    public void setBonusClearTime(LocalDateTime bonusClearTime) {
        this.bonusClearTime = bonusClearTime;
    }
}
