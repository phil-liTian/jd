package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-11
 */
public class GreenIntegralExchangeRuleDto {
    /**
     * 规则ID
     */
    @ApiModelProperty(value = "规则ID",name = "RuleId")
    @JsonProperty("RuleId")
    public long ruleId;
    /**
     * 兑换比例(积分)
     */
    @ApiModelProperty(value = "兑换比例(积分)",name = "Integral")
    @JsonProperty("Integral")
    private long integral;
    /**
     * 兑换比例(绿色值)
     */
    @JsonProperty("GreenIntegral")
    private long greenIntegral;
    /**
     * 最小兑换值
     */
    @JsonProperty("MinIntegral")
    private Long  minIntegral;
    /**
     * 最大兑换值
     */
    @JsonProperty("MaxIntegral")
    private Long maxIntegral;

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

    public long getRuleId() {
        return ruleId;
    }

    public void setRuleId(long ruleId) {
        this.ruleId = ruleId;
    }
}
