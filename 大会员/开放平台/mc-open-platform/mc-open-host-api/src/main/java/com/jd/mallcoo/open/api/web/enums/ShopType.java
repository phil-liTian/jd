package com.jd.mallcoo.open.api.web.enums;

/**
 * 商家类型枚举
 * Shop Type Enum
 */
public enum ShopType {
    /**
     * 未知
     */
    Unknown(0),

    /**
     * 品牌
     */
    Brand(1),

    /**
     * 零售
     */
    Retail(2);

    private final int value;

    ShopType(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static ShopType fromValue(int value) {
        for (ShopType type : ShopType.values()) {
            if (type.value == value) {
                return type;
            }
        }
        return Unknown;
    }
}
