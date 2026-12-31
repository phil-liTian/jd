package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 期限类型
 */
public enum LeaseDateLimitType {

    /**
     * 固定时段
     */
    FixedTimeInterval(1),

    /**
     * 租借后有效期内
     */
    EffectiveTime(2);

    private final int value;

    LeaseDateLimitType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
