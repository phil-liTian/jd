package com.jd.mallcoo.crm.enums;

public enum ActivityClearTimeTypeEnum {
    /**
     * 未设置
     */
    NONE(0),

    /**
     * 无需单独清零
     */
    NOALONECLEAR(1),

    /**
     * 在固定时间点清零
     */
    FIXATIONTIMECLEAR(2),

    /**
     * 一定时长清零
     */
    CERTAINLYDURATIONCLEAR(3);

    private int code;

    ActivityClearTimeTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }

    private static final ActivityClearTimeTypeEnum[] VALUES = ActivityClearTimeTypeEnum.values();
    public static ActivityClearTimeTypeEnum getEnum(int code) {
        for (ActivityClearTimeTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
