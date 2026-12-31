package com.jd.mallcoo.invitelease.service.contract.response;

public class RewardResult<T> {
    private Integer rewardType;
    private T result;
    private boolean success;
    private String errorMessage;

    public RewardResult(boolean isSuccess, Integer rewardType, T result) {
        this.rewardType = rewardType;
        this.result = result;
        this.success = isSuccess;
    }

    public RewardResult(Integer rewardType, String errorMessage) {
        this.rewardType = rewardType;
        this.success = false;
        this.errorMessage = errorMessage;
    }

    // getter and setter methods
    public Integer getRewardType() { return rewardType; }
    public T getResult() { return result; }
    public boolean isSuccess() { return success; }
    public String getErrorMessage() { return errorMessage; }
}