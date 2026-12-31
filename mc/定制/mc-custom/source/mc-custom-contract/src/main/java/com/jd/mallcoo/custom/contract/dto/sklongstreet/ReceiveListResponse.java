package com.jd.mallcoo.custom.contract.dto.sklongstreet;

import com.jd.mallcoo.custom.contract.base.BaseDto;

public class ReceiveListResponse extends BaseDto {
    private Long configId;
    private Long userId;
    private Integer type;
    private String ruleId;
    private Long steps;
    private Double amount;
    private Long frequency;
    private String mobile;
    private Long lotteryID;
    private String lotteryName;
    private String lotteryUrl;

    private Long ruleSteps;
    private Double ruleAmount;

    public String getLotteryUrl() {
        return lotteryUrl;
    }

    public void setLotteryUrl(String lotteryUrl) {
        this.lotteryUrl = lotteryUrl;
    }

    public Long getRuleSteps() {
        return ruleSteps;
    }

    public void setRuleSteps(Long ruleSteps) {
        this.ruleSteps = ruleSteps;
    }

    public Double getRuleAmount() {
        return ruleAmount;
    }

    public void setRuleAmount(Double ruleAmount) {
        this.ruleAmount = ruleAmount;
    }

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getLotteryID() {
        return lotteryID;
    }

    public void setLotteryID(Long lotteryID) {
        this.lotteryID = lotteryID;
    }

    public String getLotteryName() {
        return lotteryName;
    }

    public void setLotteryName(String lotteryName) {
        this.lotteryName = lotteryName;
    }
}
