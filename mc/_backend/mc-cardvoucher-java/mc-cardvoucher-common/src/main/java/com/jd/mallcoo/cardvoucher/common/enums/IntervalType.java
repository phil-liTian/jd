package com.jd.mallcoo.cardvoucher.common.enums;

/**
 * 间隔类型枚举
 */
public enum IntervalType {
    /**
     * 无
     */
    None(0),
    /**
     * 秒
     */
    Second(1),
    /**
     * 分钟
     */
    Minute(2),
    /**
     * 小时
     */
    Hour(3);

    private final int value;

    IntervalType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}