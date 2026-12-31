package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 租借物品列表排序类型
 */
public enum LeaseItemListSortType {

    /**
     * ID倒序
     */
    IdDesc(0),

    /**
     * ID正序
     */
    IdAsc(1),

    /**
     * 权重倒序
     */
    RankDesc(2),

    /**
     * 权重正序
     */
    RankAsc(3),

    /**
     * 库存倒序
     */
    InventoryDesc(4),

    /**
     * 库存正序
     */
    InventoryAsc(5),

    /**
     * 日期正序
     */
    DateAsc(6),

    /**
     * 日期倒序
     */
    DateDesc(7);

    private final int value;

    LeaseItemListSortType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
