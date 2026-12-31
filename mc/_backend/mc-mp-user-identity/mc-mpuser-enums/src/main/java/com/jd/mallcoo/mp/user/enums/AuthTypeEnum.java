package com.jd.mallcoo.mp.user.enums;

/**
 * 认证配置枚举（扩展时采用位运算枚举类型扩展值）
 *
 * @author damon
 * @date 2020-08-12
 */
public enum AuthTypeEnum {

    /**
     * 无
     */
    NONE(0, "无"),

    /**
     * 手机验证码
     */
    MOBILE(1, "手机验证码"),

    /**
     * 动态口令
     */
    GOOGLE_AUTH(2, "动态口令");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    AuthTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static AuthTypeEnum getEnum(int code) {
        for (AuthTypeEnum e : AuthTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
