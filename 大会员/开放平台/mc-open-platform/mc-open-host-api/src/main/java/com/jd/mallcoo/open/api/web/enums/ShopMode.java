package com.jd.mallcoo.open.api.web.enums;

/**
 * 商家模式枚举
 * Shop Mode Enum
 */
public enum ShopMode {
    /**
     * 未知
     */
    Unknown(0),

    /**
     * 联营
     */
    Alliance(1),

    /**
     * 自营
     */
    SelfOperated(2),

    /**
     * 租赁
     */
    Lease(3);

    private final int value;

    ShopMode(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static ShopMode fromValue(int value) {
        for (ShopMode mode : ShopMode.values()) {
            if (mode.value == value) {
                return mode;
            }
        }
        return Unknown;
    }
}
