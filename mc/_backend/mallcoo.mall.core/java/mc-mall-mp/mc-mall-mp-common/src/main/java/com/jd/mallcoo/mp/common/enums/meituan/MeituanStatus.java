package com.jd.mallcoo.mp.common.enums.meituan;

/**
 * 美团状态枚举
 */
public enum MeituanStatus {

    /**
     * 正常状态
     */
    Normal(1);

    private final int value;

    MeituanStatus(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
