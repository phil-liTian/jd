package com.jd.mallcoo.custom.contract.dto.sklongstreet;

public class SKMarketingRuleConfig {
    private String ruleId;
    private Long steps;
    private Double amount;
    private Long frequency;
    private Long weights;
    /**
     * 还可以领取的天数
     */
    private Long countDay;
    /**
     * 是否可以领取
     */
    private Boolean hasQualifications;

    public Boolean getHasQualifications() {
        return hasQualifications;
    }

    public void setHasQualifications(Boolean hasQualifications) {
        this.hasQualifications = hasQualifications;
    }

    public Long getCountDay() {
        return countDay;
    }

    public void setCountDay(Long countDay) {
        this.countDay = countDay;
    }

    public String getRuleId() {
        return ruleId;
    }

    public void setRuleId(String ruleId) {
        this.ruleId = ruleId;
    }

    public Long getSteps() {
        return steps;
    }

    public void setSteps(Long steps) {
        this.steps = steps;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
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
