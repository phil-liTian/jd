package com.jd.mallcoo.mp.user.enums;

/**
 * 日志类型枚举
 *
 * @author damon
 * @date 2020-08-13
 */
public enum LogTypEnum {

    /**
     * 登入
     */
    SIGN_IN(1, "登入"),

    /**
     * 登出
     */
    SIGN_OUT(2, "登出");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    LogTypEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static LogTypEnum getEnum(int code) {
        for (LogTypEnum e : LogTypEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
