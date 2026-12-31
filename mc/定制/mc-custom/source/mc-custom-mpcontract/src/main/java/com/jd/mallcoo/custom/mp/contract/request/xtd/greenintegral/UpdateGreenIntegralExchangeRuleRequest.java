package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;

public class UpdateGreenIntegralExchangeRuleRequest extends IdRequest {
    /**
     * 规则层级
     */
    @JsonProperty(value = "RuleLevel")
    private Integer ruleLevel;
    /**
     * 规则名称
     */
    @JsonProperty(value = "RuleName")
    private String ruleName;
    /**
     * 生效时间
     */
    @JsonProperty(value = "EffectiveTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveTime;
    /**
     * 兑换比例(积分)
     */
    @JsonProperty(value = "Integral")
    private long Integral;
    /**
     * 兑换比例(绿色值)
     */
    @JsonProperty(value = "GreenIntegral")
    private long GreenIntegral;
    /**
     * 最小兑换值
     */
    @JsonProperty(value = "MinIntegral")
    private Long  minIntegral;
    /**
     * 最大兑换值
     */
    @JsonProperty(value = "MaxIntegral")
    private Long maxIntegral;
    /**
     * 兑换限制
     * 0：不限
     * 1：每日
     */
    @JsonProperty(value = "LimitType")
    private Integer limitType;
    /**
     * 限制时间
     */
    @JsonProperty(value = "LimitNum")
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
        return Integral;
    }

    public void setIntegral(long integral) {
        Integral = integral;
    }

    public long getGreenIntegral() {
        return GreenIntegral;
    }

    public void setGreenIntegral(long greenIntegral) {
        GreenIntegral = greenIntegral;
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
