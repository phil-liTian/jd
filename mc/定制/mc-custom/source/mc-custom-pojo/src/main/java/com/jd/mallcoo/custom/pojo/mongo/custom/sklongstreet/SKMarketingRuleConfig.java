package com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet;

import org.springframework.data.mongodb.core.mapping.Field;

public class SKMarketingRuleConfig {
    @Field("RuleId")
    private String ruleId;
    @Field("Steps")
    private Long steps;
    @Field("Amount")
    private Double amount;
    @Field("Frequency")
    private Long frequency;
    @Field("Weights")
    private Long weights;

    public String getRuleId() {
        return ruleId;
    }

    public void setRuleId(String ruleId) {
        this.ruleId = ruleId;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Long getSteps() {
        return steps;
    }

    public void setSteps(Long steps) {
        this.steps = steps;
    }

    public Long getFrequency() {
        return frequency;
    }

    public void setFrequency(Long frequency) {
        this.frequency = frequency;
    }

    public Long getWeights() {
        return weights;
    }

    public void setWeights(Long weights) {
        this.weights = weights;
    }
}
