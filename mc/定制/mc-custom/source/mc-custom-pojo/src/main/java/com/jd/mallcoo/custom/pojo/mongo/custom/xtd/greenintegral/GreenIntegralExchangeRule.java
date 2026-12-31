package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-09
 */
@Document(collection = "GreenIntegralExchangeRule")
public class GreenIntegralExchangeRule extends BaseMallIdEntity {
    /**
     * 规则层级
     */
    @Field(value = "RuleLevel")
    private Integer ruleLevel;
    /**
     * 规则名称
     */
    @Field(value = "RuleName")
    private String ruleName;
    /**
     * 生效时间
     */
    @Field(value = "EffectiveTime")
    private LocalDateTime effectiveTime;
    /**
     * 兑换比例(积分)
     */
    @Field(value = "Integral")
    private long integral;
    /**
     * 兑换比例(绿色值)
     */
    @Field(value = "GreenIntegral")
    private long greenIntegral;
    /**
     * 最小兑换值
     */
    @Field(value = "MinIntegral")
    private Long  minIntegral;
    /**
     * 最大兑换值
     */
    @Field(value = "MaxIntegral")
    private Long maxIntegral;
    /**
     * 兑换限制
     * 0：不限
     * 1：每日
     */
    @Field(value = "LimitType")
    private Integer limitType;
    /**
     * 限制时间
     */
    @Field(value = "LimitNum")
    private Integer limitNum;

    public Integer getRuleLevel() {
        return ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public long getGreenIntegral() {
        return greenIntegral;
    }

    public void setGreenIntegral(long greenIntegral) {
        this.greenIntegral = greenIntegral;
    }

    public Long getMinIntegral() {
        return minIntegral;
    }

    public void setMinIntegral(Long minIntegral) {
        this.minIntegral = minIntegral;
    }

    public Long getMaxIntegral() {
        return maxIntegral;
    }

    public void setMaxIntegral(Long maxIntegral) {
        this.maxIntegral = maxIntegral;
    }

    public Integer getLimitType() {
        return limitType;
    }

    public void setLimitType(Integer limitType) {
        this.limitType = limitType;
    }

    public Integer getLimitNum() {
        return limitNum;
    }

    public void setLimitNum(Integer limitNum) {
        this.limitNum = limitNum;
    }
}
