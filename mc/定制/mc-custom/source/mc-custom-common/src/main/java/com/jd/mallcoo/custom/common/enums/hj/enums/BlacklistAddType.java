package com.jd.mallcoo.custom.common.enums.hj.enums;

/**
 * 黑名单加入方式枚举
 */
public enum BlacklistAddType {
    /**
     * 自动加入
     */
    AUTO_ADD(1, "自动加入"),
    
    /**
     * 手动加入
     */
    MANUAL_ADD(2, "手动加入");

    private final int code;
    private final String desc;

    BlacklistAddType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static BlacklistAddType getByCode(int code) {
        for (BlacklistAddType type : BlacklistAddType.values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}