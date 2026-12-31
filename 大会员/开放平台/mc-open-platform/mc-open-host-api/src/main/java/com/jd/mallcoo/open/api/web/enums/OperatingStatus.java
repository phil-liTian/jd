package com.jd.mallcoo.open.api.web.enums;

/**
 * 营业状态枚举
 * Operating Status Enum
 */
public enum OperatingStatus {
    /**
     * 正常营业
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

    OperatingStatus(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static OperatingStatus fromValue(int value) {
        for (OperatingStatus status : OperatingStatus.values()) {
            if (status.value == value) {
                return status;
            }
        }
        return Normal;
    }
}
