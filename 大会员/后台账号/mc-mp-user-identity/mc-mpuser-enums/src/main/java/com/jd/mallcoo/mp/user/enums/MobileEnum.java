package com.jd.mallcoo.mp.user.enums;

/**
 * 手机号验证类别
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/18 10:30
 */
public enum MobileEnum {

    /**
     * 注册
     */
    REGISTER(1, "注册"),

    /**
     * 重置密码
     */
    RESET_PASSWORD(2, "重置密码"),

    /**
     * 修改手机
     */
    UPDATE_PHONE(3, "修改手机"),

    /**
     * 登录
     */
    LOGIN(4, "登录"),

    /**
     * 购买团购
     */
    BUY_TUAN(5, "购买团购"),

    /**
     * 实名认证
     */
    REAL_NAME_AUTH(6, "实名认证");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    MobileEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static MobileEnum getEnum(int code) {
        for (MobileEnum e : MobileEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
