package com.jd.mallcoo.crm.enums;

/**
 * 积分订单化Task类型
 */
public enum BonusOrderTaskTypeEnum {
    /**
     * 基础积分生产
     */
    BASICBONUSPRODUCT(1, "基础积分生产"),

    /**
     * 活动生产积分
     */
    ACTIVITYBONUSPRODUCT(2, "活动生产积分"),

    /**
     * 积分使用/积分消费
     */
    BONUSUSE(3, "积分使用/积分消费"),

    /**
     * 基础积分清零任务
     */
    BASICBONUSCLEAR(4, "基础积分清零任务"),

    /**
     * 活动积分清零任务
     */
    ACTIVITYBONUSCLEAR(5, "活动积分清零任务"),

    /**
     * 基础积分清零计划更改任务
     */
    BASICBONUSCLEARUPDATE(6, "基础积分清零计划更改任务");

    private final int code;

    private final String desc;

    public String getDesc() {
        return desc;
    }

    BonusOrderTaskTypeEnum(int code, String desc) {

        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return this.code;
    }


    private static final BonusOrderTaskTypeEnum[] VALUES = BonusOrderTaskTypeEnum.values();

    public static BonusOrderTaskTypeEnum getEnum(int code) {
        for (BonusOrderTaskTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}

