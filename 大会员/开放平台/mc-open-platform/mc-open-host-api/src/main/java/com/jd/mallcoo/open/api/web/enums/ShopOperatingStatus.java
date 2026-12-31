package com.jd.mallcoo.open.api.web.enums;

/**
 * 商家营业状态枚举
 * Shop Operating Status Enum
 */
public enum ShopOperatingStatus {
    /**
     * 正常
     */
    Normal(0),

    /**
     * 装修中
     */
    UnderRenovation(1),

    /**
     * 暂停营业
     */
    Suspended(2),

    /**
     * 已关闭
     */
    Closed(3);

    private final int value;

    ShopOperatingStatus(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static ShopOperatingStatus fromValue(int value) {
        for (ShopOperatingStatus status : ShopOperatingStatus.values()) {
            if (status.value == value) {
                return status;
            }
        }
        return Normal;
    }
}
