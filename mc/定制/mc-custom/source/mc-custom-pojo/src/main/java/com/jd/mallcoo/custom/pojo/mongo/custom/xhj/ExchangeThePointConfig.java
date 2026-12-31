package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
@Document(collection ="XHJExchangeThePointRule")
public class ExchangeThePointConfig extends  BaseEntity {

    /**
     * mallId
     */
    @Field("MallID")
    private Long mallId;

    /**
     * 开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 猫酷积分
     */
    @Field("Bonus")
    private long bonus;
    /**
     * ThePoint积分
     */
    @Field("ThePoint")
    private long thePoint;

    /**
     * 港币
     */
    @Field("HKDollar")
    private BigDecimal hkDollar;
    /**
     * 最低兑换值
     */
    @Field("MinBonus")
    private long minBonus;

    /**
     * 最高兑换值
     */
    @Field("MaxBonus")
    private long maxBonus;

    /**
     * 每人每日限制
     */
    @Field("LimitDay")
    private ExchangeLimit limitDay;

    /**
     * 每人每月限制
     */
    @Field("LimitMonth")
    private ExchangeLimit limitMonth;
    /**
     * 每人每年限制
     */
    @Field("LimitQuarter")
    private ExchangeLimit limitQuarter;
    /**
     *规则
     */
    @Field("Rule")
    private String rule;
    /**
     * 排除的bi标签
     */
    @Field("ExcludeBiTag")
    private String excludeBiTag;
    /**
     * 分享图片
     */
    @Field("ShareContent")
    private ShareContent shareContent;
    /**
     * 注册协议
     */
    @Field("RegisterAgreement")
    private  String registerAgreement;
    /**
     *兑换协议
     */
    @Field("ExchangeAgreement")
    private  String  exchangeAgreement;

    public String getExcludeBiTag() {
        return excludeBiTag;
    }

    public void setExcludeBiTag(String excludeBiTag) {
        this.excludeBiTag = excludeBiTag;
    }

    public ShareContent getShareContent() {
        return shareContent;
    }

    public void setShareContent(ShareContent shareContent) {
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

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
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

    public ExchangeLimit getLimitDay() {
        return limitDay;
    }

    public void setLimitDay(ExchangeLimit limitDay) {
        this.limitDay = limitDay;
    }

    public ExchangeLimit getLimitMonth() {
        return limitMonth;
    }

    public void setLimitMonth(ExchangeLimit limitMonth) {
        this.limitMonth = limitMonth;
    }

    public ExchangeLimit getLimitQuarter() {
        return limitQuarter;
    }

    public void setLimitQuarter(ExchangeLimit limitQuarter) {
        this.limitQuarter = limitQuarter;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }
}
