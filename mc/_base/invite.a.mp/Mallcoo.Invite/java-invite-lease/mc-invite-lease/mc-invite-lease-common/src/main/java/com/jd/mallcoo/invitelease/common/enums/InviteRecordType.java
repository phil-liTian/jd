package com.jd.mallcoo.invitelease.common.enums;

/**
 * 邀请记录类型枚举
 */
public enum InviteRecordType {
    /**
     * 无
     */
    NONE(0, "无"),
    
    /**
     * 邀请开卡绑卡
     */
    OPEN_CARD(1, "邀请开卡绑卡"),
    
    /**
     * 邀请成为付费会员
     */
    MEMBER_PLUE(2, "邀请成为付费会员"),
    
    /**
     * 邀请绑定身份证
     */
    BIND_ID_NUM(3, "邀请绑定身份证"),
    
    /**
     * 企微邀新活动
     */
    WX_INVITE(4, "企微邀新活动"),
    
    /**
     * 学生邀新活动
     */
    STUDENT_INVITE(5, "学生邀新活动");

    private final int code;
    private final String description;

    InviteRecordType(int code, String description) {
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