package com.jd.mallcoo.invitelease.common.enums;

/**
 * 邀请活动类型枚举
 */
public enum InviteActivityType {
    /**
     * 定制邀请活动
     */
    CUSTOM_INVITE(0, "定制邀请活动"),
    
    /**
     * 标准产品邀请活动
     */
    NORMAL_INVITE(1, "标准产品邀请活动"),
    
    /**
     * 标准产品邀新-企微邀新活动
     */
    WX_INVITE(2, "标准产品邀新-企微邀新活动"),
    
    /**
     * PaaS-学生邀新活动-大悦城
     */
    STUDENT_INVITE(3, "PaaS-学生邀新活动");

    private final int code;
    private final String description;

    InviteActivityType(int code, String description) {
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