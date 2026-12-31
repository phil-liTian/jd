package com.jd.mallcoo.custom.mp.contract.request.xhj.thePoint;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint.ExchangeLimitDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.thePoint.ShareContentDto;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
public class UpdateExchangeConfigRequest extends BaseMallIDRequest {
    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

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
     * 每人每日限制
     */
    @JsonProperty("LimitDay")
    private ExchangeLimitDto limitDay;

    /**
     * 每人每月限制
     */
    @JsonProperty("LimitMonth")
    private ExchangeLimitDto limitMonth;
    /**
     * 每人每年限制
     */
    @JsonProperty("LimitQuarter")
    private ExchangeLimitDto limitQuarter;
    /**
     *规则
     */
    @JsonProperty("Rule")
    private String rule;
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
    /**
     * 排除的bi标签
     */
    @JsonProperty("ExcludeBiTag")
    private String excludeBiTag;

    public String getExcludeBiTag() {
        return excludeBiTag;
    }

    public void setExcludeBiTag(String excludeBiTag) {
        this.excludeBiTag = excludeBiTag;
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

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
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

    public ExchangeLimitDto getLimitDay() {
        return limitDay;
    }

    public void setLimitDay(ExchangeLimitDto limitDay) {
        this.limitDay = limitDay;
    }

    public ExchangeLimitDto getLimitMonth() {
        return limitMonth;
    }

    public void setLimitMonth(ExchangeLimitDto limitMonth) {
        this.limitMonth = limitMonth;
    }

    public ExchangeLimitDto getLimitQuarter() {
        return limitQuarter;
    }

    public void setLimitQuarter(ExchangeLimitDto limitQuarter) {
        this.limitQuarter = limitQuarter;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }
}
