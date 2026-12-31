package com.jd.mallcoo.invitelease.common.enums;

/**
 * 邀请状态枚举
 */
public enum InviteStatus {
    /**
     * 无
     */
    NONE(0, "无"),
    
    /**
     * 下线
     */
    OFF_LINE(1, "下线"),
    
    /**
     * 上线
     */
    ON_LINE(2, "上线");

    private final int code;
    private final String description;

    InviteStatus(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }
}