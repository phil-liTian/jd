package com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
@Document(collection = "SKLongReceiveRecords")
public class SKLongReceiveRecords extends BaseMallIdEntity {
    @Field("ConfigId")
    private Long configId;
    @Field("UserId")
    private Long userId;
    @Field("Type")
    private Integer type;

    @Field("RuleId")
    private String ruleId;

    @Field("Steps")
    private Long steps;

    @Field("Amount")
    private Double amount;

    @Field("Frequency")
    private Long frequency;

    @Field("Mobile")
    private String mobile;

    @Field("LotteryID")
    private Long lotteryID;

    @Field("LotteryName")
    private String lotteryName;

    @Field("LotteryUrl")
    private String lotteryUrl;

    @Field("RuleSteps")
    private Long ruleSteps;
    @Field("RuleAmount")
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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
