package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 租借提醒类型
 */
public enum LeaseRemindType {

    /**
     * 待出借
     */
    WaitLend(1),

    /**
     * 待归还
     */
    WaitRemand(2),

    /**
     * 已归还
     */
    Remand(3);

    private final int value;

    LeaseRemindType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
