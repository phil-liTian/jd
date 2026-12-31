package com.jd.mallcoo.mp.user.enums;

/**
 * 短信验证码类型
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/18 10:22
 */
public enum SmsEnum {

    /**
     * 注册
     */
    REGISTER(1, "注册"),

    /**
     * 登陆
     */
    LOGIN(2, "登陆"),

    /**
     * 忘记密码
     */
    GO_GET_PWD(3, "忘记密码"),

    /**
     * 修改密码
     */
    CHANGE_PWD(4, "修改密码"),

    /**
     * 绑定手机
     */
    BIND_MOBILE(5, "绑定手机"),

    /**
     * 积分兑换
     */
    BONUS_EXCHANGE(6, "积分兑换"),

    /**
     * 更换手机号
     */
    CHANGE_MOBILE(7, "更换手机号"),

    /**
     * 切换账号
     */
    CHANGE_ACCOUNT(8, "切换账号");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    SmsEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static SmsEnum getEnum(int code) {
        for (SmsEnum e : SmsEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
