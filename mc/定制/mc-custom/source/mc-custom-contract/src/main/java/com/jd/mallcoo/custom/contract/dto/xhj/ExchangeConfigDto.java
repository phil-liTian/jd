package com.jd.mallcoo.custom.contract.dto.xhj;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.math.BigDecimal;

/**
 * @author liuxiaoqing45
 * @date 2025-06-23
 */
public class ExchangeConfigDto {
    /**
     * 猫酷积分
     */
    @JsonProperty("Bonus")
    private long bonus;
    /**
     * ThePoint积分
     */
    @JsonProperty("ThePoint")
    private long thePoint;

    /**
     * 港币
     */
    @JsonProperty("HKDollar")
    private BigDecimal hkDollar;
    /**
     * 最低兑换值
     */
    @JsonProperty("MinBonus")
    private long minBonus;

    /**
     * 最高兑换值
     */
    @JsonProperty("MaxBonus")
    private long maxBonus;
    /**
     *规则
     */
    @JsonProperty("Rule")
    private String rule;

    /**
     * 是否绑定
     */
    @JsonProperty("IsBind")
    private boolean hasBind;

    /**
     * 是否达上限
     */
    @JsonProperty("IsLimit")
    private boolean hasLimit;
    /**
     * 分享图片
     */
    @JsonProperty("ShareContent")
    private ShareContentDto shareContent;
    /**
     * 注册协议
     */
    @JsonProperty("RegisterAgreement")
    private  String registerAgreement;
    /**
     *兑换协议
     */
    @JsonProperty("ExchangeAgreement")
    private  String  exchangeAgreement;

    public boolean isHasLimit() {
        return hasLimit;
    }

    public void setHasLimit(boolean hasLimit) {
        this.hasLimit = hasLimit;
    }

    public ShareContentDto getShareContent() {
        return shareContent;
    }

    public void setShareContent(ShareContentDto shareContent) {
        this.shareContent = shareContent;
    }

    public String getRegisterAgreement() {
        return registerAgreement;
    }

    public void setRegisterAgreement(String registerAgreement) {
        this.registerAgreement = registerAgreement;
    }

    public String getExchangeAgreement() {
        return exchangeAgreement;
    }

    public void setExchangeAgreement(String exchangeAgreement) {
        this.exchangeAgreement = exchangeAgreement;
    }

    public boolean isHasBind() {
        return hasBind;
    }

    public void setHasBind(boolean hasBind) {
        this.hasBind = hasBind;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getThePoint() {
        return thePoint;
    }

    public void setThePoint(long thePoint) {
        this.thePoint = thePoint;
    }

    public BigDecimal getHkDollar() {
        return hkDollar;
    }

    public void setHkDollar(BigDecimal hkDollar) {
        this.hkDollar = hkDollar;
    }

    public long getMinBonus() {
        return minBonus;
    }

    public void setMinBonus(long minBonus) {
        this.minBonus = minBonus;
    }

    public long getMaxBonus() {
        return maxBonus;
    }

    public void setMaxBonus(long maxBonus) {
        this.maxBonus = maxBonus;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }
}
