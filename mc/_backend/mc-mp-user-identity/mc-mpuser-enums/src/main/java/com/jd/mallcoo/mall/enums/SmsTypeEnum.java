package com.jd.mallcoo.mall.enums;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/8 11:56
 */
public enum SmsTypeEnum {

    /**
     * 登录
     */
    Login(2, "登录"),

    /**
     * 后台用户绑定手机
     */
    BIND_MOBILE(5, "后台用户绑定手机");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    SmsTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static SmsTypeEnum getEnum(int code) {
        for (SmsTypeEnum e : SmsTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
