package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 租借物品模型状态
 */
public enum LeaseItemModelStatus {

    Other(0),

    /**
     * 正常
     */
    Normal(1),

    /**
     * 库存不足
     */
    NoInventory(2),

    /**
     * 临近租借期限
     */
    NearLeaseTimeLimit(3),

    /**
     * 达到租借数量上限
     */
    ReachLeaseLimit(4),

    /**
     * 超过租借期限
     */
    OutLeaseTimeLimit(5);

    private final int value;

    LeaseItemModelStatus(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
