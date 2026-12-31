package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-11-11
 */
public class PutInCoupon {
    /**
     * 券
     */
    @Field(value = "Name")
    private String name;
    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID ;

    /**
     * 券编码
     */
    @Field(value = "RuleID")
    private long ruleID ;
    /**
     * 投放量
     */
    @Field(value = "PutInCount")
    private int putInCount ;

    /**
     * 派发数量
     * 单次派发数量
     */
    @Field(value = "RewardCount")
    private int rewardCount ;
    /**
     * 剩余量
     */
    @Field(value = "RemainCount")
    private int remainCount;
    /**
     * 券类型
     */
    @JsonProperty(value = "Type")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public int getPutInCount() {
        return putInCount;
    }

    public void setPutInCount(int putInCount) {
        this.putInCount = putInCount;
    }

    public int getRewardCount() {
        return rewardCount;
    }

    public void setRewardCount(int rewardCount) {
        this.rewardCount = rewardCount;
    }
    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }
}
