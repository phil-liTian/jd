package com.jd.mallcoo.invitelease.common.enums;

/**
 * 奖励状态枚举
 */
public enum RewardStatus {
    /**
     * 未奖励
     */
    NOT_REWARD(1, "未奖励"),
    
    /**
     * 发放成功
     */
    SUCCESS(2, "发放成功"),
    
    /**
     * 部分成功
     */
    PARTIAL_SUCCESS(3, "部分成功"),
    
    /**
     * 等待发放
     */
    WAIT_REWARD(4, "等待发放"),
    
    /**
     * 发放失败
     */
    FAIL(-2, "发放失败");

    private final int code;
    private final String description;

    RewardStatus(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }
}