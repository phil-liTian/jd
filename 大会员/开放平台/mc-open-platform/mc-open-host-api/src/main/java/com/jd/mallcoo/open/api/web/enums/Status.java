package com.jd.mallcoo.open.api.web.enums;

/**
 * 状态枚举
 * Status Enum
 */
public enum Status {
    /**
     * 删除
     */
    Deleted(-1),

    /**
     * 正常
     */
    Normal(0),

    /**
     * 禁用
     */
    Disabled(1);

    private final int value;

    Status(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }

    public static Status fromValue(int value) {
        for (Status status : Status.values()) {
            if (status.value == value) {
                return status;
            }
        }
        return Normal;
    }
}
