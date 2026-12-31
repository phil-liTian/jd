package com.jd.mallcoo.custom.common.enums.hj.enums;

/**
 * 黑名单违规类型枚举
 */
public enum ViolationType {
    /**
     * 过号违规
     */
    MISSED_CALL_VIOLATION(1, "过号违规"),
    
    /**
     * 一般违规
     */
    MINOR_VIOLATION(2, "一般违规"),
    
    /**
     * 严重违规
     */
    SERIOUS_VIOLATION(3, "严重违规"),
    
    /**
     * 禁止排号
     */
    QUEUE_FORBIDDEN(4, "禁止排号");

    private final int code;
    private final String desc;

    ViolationType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ViolationType getByCode(int code) {
        for (ViolationType type : ViolationType.values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}