package com.jd.mallcoo.cardvoucher.mp.business;

/**
 * 数据权限类型
 */
public enum DataPermissionType {
    /**
     * 无意义 | 0
     */
    NONE(0),

    /**
     * 列表查看 | 1
     */
    QUERY(1),

    /**
     * 数据导出
     */
    EXPORT(2);

    private final int value;

    DataPermissionType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
