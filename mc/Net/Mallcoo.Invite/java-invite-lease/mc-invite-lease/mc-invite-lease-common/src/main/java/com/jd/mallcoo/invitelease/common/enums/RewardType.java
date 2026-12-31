package com.jd.mallcoo.invitelease.common.enums;

/**
 * 奖励类型枚举
 */
public enum RewardType {
    /**
     * 积分
     */
    BONUS(1, "积分"),
    
    /**
     * 抽奖机会
     */
    GAME(2, "抽奖机会"),
    
    /**
     * 券
     */
    COUPON(3, "券"),
    
    /**
     * 团购
     */
    TUAN(4, "团购"),
    
    /**
     * 满赠
     */
    MANZENG(5, "满赠");

    private final int code;
    private final String description;

    RewardType(int code, String description) {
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