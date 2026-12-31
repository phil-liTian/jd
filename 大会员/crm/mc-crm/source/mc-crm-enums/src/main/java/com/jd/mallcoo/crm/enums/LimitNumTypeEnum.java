package com.jd.mallcoo.crm.enums;

public enum LimitNumTypeEnum {
    /**
     * 未设置
     */
    NONE(0,"未设置"),

    /**
     * 活动期间每人
     */
    ACTIVITY_PERIOD (1,"活动期间每人"),
    /**
     * 活动期间每人每天
     */
    ACTIVITY_PERIOD_DAY (2,"活动期间每人每天"),

    /**
     * 活动期间每人每周
     */
    ACTIVITY_PERIOD_WEEK(3,"活动期间每人每周"),

    /**
     * 活动期间每人每月
     */
    ACTIVITY_PERIOD_MONTH (4,"活动期间每人每月")
    ;
    private final int code;
    private final String desc;

    LimitNumTypeEnum(int code,String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return this.code;
    }
    public String getDesc() {
        return this.desc;
    }

    private static final LimitNumTypeEnum[] VALUES = LimitNumTypeEnum.values();
    public static LimitNumTypeEnum getEnum(int code) {
        for (LimitNumTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
