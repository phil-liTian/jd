package com.jd.mallcoo.mp.user.enums;

/**
 * 认证配置枚举
 *
 * @author damon
 * @date 2020-08-12
 */
public enum AuthOrgEnum {
    /**
     * 集团商场用户
     */
    GROUP(1, "集团商场用户"),

    /**
     * 单商场用户
     */
    MALL(2, "单商场用户"),

    /**
     * 单商家用户
     */
    SHOP(3, "单商家用户");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    AuthOrgEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static AuthOrgEnum getEnum(int code) {
        for (AuthOrgEnum e : AuthOrgEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
