package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 奖励日志
 * @author mallcoo
 */
public class RewardLog {
    
    /**
     * 奖励类型
     */
    @Field("RewardType")
    private Integer rewardType;
    
    /**
     * 奖励名称
     */
    @Field("Name")
    private String name;
    
    /**
     * 奖励数量
     */
    @Field("Count")
    private Integer count;

    @Field("IsSuccess")
    private boolean isSuccess;

    @Field("ErrorMsg")
    private String errorMsg;
    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public boolean isSuccess() {
        return isSuccess;
    }

    public void setSuccess(boolean success) {
        isSuccess = success;
    }

    public String getErrorMsg() {
        return errorMsg;
    }

    public void setErrorMsg(String errorMsg) {
        this.errorMsg = errorMsg;
    }
}