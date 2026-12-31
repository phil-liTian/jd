package com.jd.mallcoo.crm.contract.response.dto;

import java.math.BigDecimal;

public class MallCardUpDeDTO {

    /**
     * 是否发生升级
     */
    private boolean isUp;


    /**
     * 调级之前卡等级
     */
    private String cardTypeBefore;


    /**
     * 调级之后卡等级
     */
    private String CardTypeAfter;


    /**
     * 总积分/消费
     */
    private BigDecimal TotalNumber;


    /**
     * 当前卡等级
     */
    private long CurrentMemberCardConfigID;


    /**
     * 是否调用第三方规则
     */
    private boolean IsCallUpgradeRules;

    public boolean getIsCallUpgradeRules() {
        return IsCallUpgradeRules;
    }

    public void setIsCallUpgradeRules(boolean callUpgradeRules) {
        IsCallUpgradeRules = callUpgradeRules;
    }

    /**
     * 升级描述
     */
    private String Desc;

    public boolean isUp() {
        return isUp;
    }

    public void setUp(boolean up) {
        isUp = up;
    }

    public String getCardTypeBefore() {
        return cardTypeBefore;
    }

    public void setCardTypeBefore(String cardTypeBefore) {
        this.cardTypeBefore = cardTypeBefore;
    }

    public String getCardTypeAfter() {
        return CardTypeAfter;
    }

    public void setCardTypeAfter(String cardTypeAfter) {
        CardTypeAfter = cardTypeAfter;
    }

    public BigDecimal getTotalNumber() {
        return TotalNumber;
    }

    public void setTotalNumber(BigDecimal totalNumber) {
        TotalNumber = totalNumber;
    }

    public long getCurrentMemberCardConfigID() {
        return CurrentMemberCardConfigID;
    }

    public void setCurrentMemberCardConfigID(long currentMemberCardConfigID) {
        CurrentMemberCardConfigID = currentMemberCardConfigID;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public MallCardUpDeDTO(){
        this.setUp(false);
        this.setIsCallUpgradeRules(false);
    }

}
