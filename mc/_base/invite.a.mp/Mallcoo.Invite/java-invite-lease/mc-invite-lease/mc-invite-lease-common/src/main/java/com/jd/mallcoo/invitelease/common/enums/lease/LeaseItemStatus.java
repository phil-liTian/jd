package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 租借物品状态
 */
public enum LeaseItemStatus {

    /**
     * 无意义
     */
    None(0),

    /**
     * 已上架
     */
    OnShelves(1),

    /**
     * 已下架
     */
    OutShelves(2),

    /**
     * 已删除
     */
    Delete(3);

    private final int value;

    LeaseItemStatus(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
