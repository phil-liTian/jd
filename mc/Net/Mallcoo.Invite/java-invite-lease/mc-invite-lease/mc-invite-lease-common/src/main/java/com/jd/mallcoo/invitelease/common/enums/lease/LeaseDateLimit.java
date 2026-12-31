package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 租借期限的天数部分
 */
public enum LeaseDateLimit {

    /**
     * 无
     */
    None(-1),

    /**
     * 当天
     */
    Today(0),

    /**
     * 次日
     */
    Tomorrow(1),

    /**
     * 第三天
     */
    DayAfterTomorrow(2),

    /**
     * 第七天
     */
    AWeek(6),

    /**
     * 第十五天
     */
    HalfAMonth(14);

    private final int value;

    LeaseDateLimit(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
